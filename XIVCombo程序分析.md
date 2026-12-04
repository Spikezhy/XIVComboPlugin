# XIVCombo（FF14 卫月连招整合插件）程序分析

> 分析对象：`D:\proj\FF14`（XIVComboPlugin，Dalamud 插件）
> 功能定位：把 FF14 中的连招链、互斥技能合并到**单个热键按钮**上，按键时由插件实时决定该次实际释放/显示的技能。
> 本文档描述的是「技能图标替换 + 连招状态机」插件，**不包含自动按键或自动施法**。

---

## 1. 项目总览

| 项目 | 内容 |
|---|---|
| 类型 | Dalamud 插件（C# / .NET），宿主为 FF14 游戏进程 |
| 入口 | `XIVComboPlugin/XIVComboPlugin.cs` → `XIVCombo : IDalamudPlugin` |
| 游戏内命令 | `/pcombo` 打开配置界面；`/pcombo set/unset/toggle/setall/unsetall` 批量管理 |
| 覆盖职业 | 约 30 个职业/生产采集文件（`Combos/*.cs`），64 个 `CustomCombo` 子类，约 60+ 条可开关的连招预设 |
| 核心机制 | Hook 游戏内 `ActionManager.GetAdjustedActionId`，按连招状态返回替换后的 ActionID |

**目录结构：**

```
FF14/
├── XIVCombo.sln
├── README.md / statement.md
├── res/                          # README 演示 GIF
└── XIVComboPlugin/
    ├── XIVComboPlugin.cs         # 插件入口、命令处理
    ├── Service.cs                # 全局服务定位器（IoC）
    ├── IconReplacer.cs           # ★ 核心 Hook：图标/技能 ID 替换 + 热键着色
    ├── CustomCombo.cs            # ★ 连招基类（状态判定 API）
    ├── CustomComboPreset.cs      # 预设枚举（每条连招的元数据）
    ├── CustomComboCache.cs       # Buff/CD/职业量谱缓存
    ├── ComboAction.cs            # 替换结果结构（ActionID + Tint）
    ├── CooldownData.cs           # 内存中的冷却数据结构
    ├── PluginConfiguration.cs    # 持久化配置
    ├── PluginAddressResolver.cs  # 特征码扫描（连招计时器等地址）
    ├── Attributes/               # 预设标注（信息/冲突/父子/分组/图标/着色）
    ├── Combos/                   # ★ 各职业连招实现（26+ 文件）
    └── Interface/                # ImGui 配置窗口 / 更新日志 / 首次弹窗
```

---

## 2. 整体架构框图

```mermaid
flowchart TB
    subgraph Host["FF14 游戏进程（宿主）"]
        AM["ActionManager<br/>GetAdjustedActionId / Combo 状态"]
        UI["热键栏 UI<br/>_ActionBar* / _ActionCross"]
        GS["游戏数据<br/>Lumina Action 表 / 职业量谱"]
    end

    subgraph Plugin["XIVCombo 插件"]
        Entry["XIVComboPlugin<br/>入口：注册服务/命令/窗口"]
        SVC["Service<br/>服务定位器"]
        IR["IconReplacer<br/>★ Hook 拦截层"]
        Base["CustomCombo 基类<br/>★ 连招判定框架"]
        Preset["CustomComboPreset<br/>预设枚举 + Attributes 元数据"]
        Cache["CustomComboCache<br/>Buff / CD / 量谱缓存"]
        Cfg["PluginConfiguration<br/>启用集合 / 着色配置"]
        UIW["Interface<br/>ConfigWindow / OneTimeModal / Changelog"]
        Jobs["Combos/*.cs<br/>各职业连招实现<br/>（64 个 CustomCombo 子类）"]
    end

    Entry --> SVC
    Entry --> UIW
    SVC --- Cfg
    SVC --- IR
    SVC --- Cache
    IR -- "反射扫描全部 CustomCombo 子类" --> Base
    Base --> Jobs
    Jobs --> Preset
    Base -- "读取启用状态" --> Cfg
    Base -- "查 Buff/CD/量谱" --> Cache
    UIW -- "读写配置" --> Cfg

    AM -- "Hook：每次图标/技能解析" --> IR
    IR -- "TryInvoke 判定" --> Base
    IR -- "返回替换 ActionID" --> AM
    IR -- "PreDraw 时改写图标颜色" --> UI
    Cache -- "Framework.Update 每帧失效" --> GS
    IR -- "读 ComboTimer / LastComboMove" --> AM
```

---

## 3. 运行时核心流程框图（一次按键/图标解析）

```mermaid
flowchart TD
    Start["游戏调用 GetAdjustedActionId(actionID)"] --> Detour["IconReplacer.GetIconDetour（Hook 驱逐函数）"]
    Detour --> Null{"LocalPlayer 存在？"}
    Null -- 否 --> Orig["调用原函数返回"]
    Null -- 是 --> Read["读取连招上下文：<br/>lastComboMove、comboTime、level"]
    Read --> Loop["遍历 customCombos 列表"]
    Loop --> Try["combo.TryInvoke(...)"]
    Try --> Chk1{"preset 已启用<br/>且插件总开关开启？"}
    Chk1 -- 否 --> Next["下一个 combo"]
    Chk1 -- 是 --> Chk2{"职业匹配<br/>JobID/ClassID？"}
    Chk2 -- 否 --> Next
    Chk2 -- 是 --> Invoke["调用子类 Invoke()<br/>（职业连招状态机）"]
    Invoke --> Chk3{"返回 ActionID ≠ 0<br/>且 ≠ 原 ID？"}
    Chk3 -- 否 --> Next
    Chk3 -- 是 --> Ret["记录 Tint 颜色 →<br/>返回 newActionID"]
    Ret --> End["游戏按新 ActionID<br/>显示/执行技能"]
    Next --> Loop
    Loop -- "无匹配" --> Orig2["清着色缓存，调用原函数"]
```

**着色支线（热键图标变色）：**

```mermaid
flowchart LR
    PD["AddonEvent.PreDraw<br/>（热键栏每帧绘制前）"] --> On{"开启图标重着色？"}
    On -- 否 --> RS["RestoreAllColors 还原游戏原色"]
    On -- 是 --> Slot["遍历热键槽位"]
    Slot --> Hit{"槽位技能在<br/>activeIconColors 中？"}
    Hit -- 是 --> Write["按 Vibrant/Shade/Glow<br/>改写 Multiply/Add 通道"]
    Hit -- 否 --> Rest["还原该槽位原色"]
```

---

## 4. 功能模块说明

### 4.1 入口模块 — `XIVComboPlugin.cs`

| 职责 | 说明 |
|---|---|
| 插件生命周期 | 构造时创建 `Service`、配置、地址解析、`CustomComboCache`、`IconReplacer`、窗口系统；`Dispose` 时反注册 |
| 命令处理 | `/pcombo` 打开 GUI；子命令 `set` / `unset` / `toggle` / `setall` / `unsetall` 直接改 `EnabledActions` 并存盘 |
| 职业页自动切换 | `AutoJobChange` 开启时，打开配置按当前职业定位 Tab |

### 4.2 服务定位器 — `Service.cs`

静态聚合 Dalamud 注入的全部服务（`IObjectTable`、`ICondition`、`IJobGauges`、`IAddonLifecycle`、`IDataManager`…）以及插件自建的 4 个核心对象：

- `Configuration` — 配置
- `ComboCache` — 状态缓存
- `IconReplacer` — Hook 层
- `Address` — 地址解析结果

所有连招代码通过它访问游戏状态，避免层层传参。

### 4.3 Hook 替换层 — `IconReplacer.cs`（核心）

1. **反射装载**：扫描程序集内所有继承 `CustomCombo` 的非抽象类并实例化，形成 `customCombos` 列表。
2. **双 Hook**：
   - `ActionManager.GetAdjustedActionId` → `GetIconDetour`：技能 ID 替换主入口。
   - `IsActionIdReplaceable`（特征码扫描）→ 恒返回 1，告知游戏「该技能可被替换」。
3. **上下文读取**：从 `ActionManager.Combo` 内存读 `ComboTimer`、`LastComboMove`（经 `PluginAddressResolver` 定位）。
4. **异常兜底**：`try/catch` 保证任何连招逻辑异常都回退原函数，「不把游戏搞崩」。
5. **图标着色**：监听热键栏 `PreDraw`，按 `activeIconColors` 改写 `AtkImageNode` 的 Multiply/Add 通道；支持三种着色算法：
   - `Vibrant`：全色相重着色（最强）
   - `Shade`：仅乘法变暗
   - `Glow`：仅加法发光
   - 并记录游戏自身的「不可用变暗」值，还原时不破坏原状态。

### 4.4 连招基类 — `CustomCombo.cs`

**门禁（`TryInvoke`）**：启用检查 → 职业匹配（含 DOH/DOL 归并）→ 调子类 `Invoke` → 结果非空且有变化才算替换成功。

**子类需实现**：

```csharp
protected abstract ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level);
```

**提供给职业实现的工具 API（节选）：**

| 类别 | 方法 |
|---|---|
| 连招状态 | `IsOriginal` / `OriginalHook` |
| Buff/Debuff | `HasEffect` / `FindEffect` / `TargetHasEffect` / `HasEffectAny`… |
| 冷却 | `GetCooldown` / `IsCooldownUsable` / `IsRecharging` / `GetRemainingCharges` |
| 冷却择优 | `CalcBestAction`（多技能按 CD 优先级统一打分，优先可用、优先快充满） |
| 职业量谱 | `GetJobGauge<T>()` |
| 战场条件 | `InCombat` / `HasTarget` / `TargetIsEnemy` / `InMeleeRange` / `IsInInstance` / `IsInParty` |
| UI 反馈 | `Tint`（读取用户配置的图标着色） |

### 4.5 预设与元数据 — `CustomComboPreset.cs` + `Attributes/`

`CustomComboPreset` 枚举是**每条连招功能的唯一 ID**，通过特性（Attribute）携带全部元数据：

| Attribute | 作用 |
|---|---|
| `CustomComboInfo` | 显示名、描述、职业 JobID、排序（`CallerLineNumber`） |
| `SectionCombo` | 配置界面分组标题（如 “Single Target”） |
| `ConflictingCombos` | 互斥预设（启用 A 必须禁用 B） |
| `ParentCombo` | 父子依赖（子功能依赖父功能开启） |
| `IconsCombo` | 界面上展示的「图标演变示意」 |
| `TintableCombo` | 标记该预设可在 UI 中配置热键图标颜色 |

命名约定：`XxxAny = AdvAny + JobID` 的「职业占位预设」用于 `TryInvoke` 的第一层职业门禁（`Preset` 属性），实际开关是具体子预设。

### 4.6 职业连招实现 — `Combos/*.cs`

每个文件两部分：

1. **静态常量类**（如 `DRK`）：技能 ID、Buff/Debuff ID、解锁等级表 —— 数据与逻辑分离。
2. **一个或多个 `CustomCombo` 子类**：写 `Invoke` 状态机。

**示例：暗血三连（`DarkSouleater`）**

```text
热键放「噬魂Souleater」
  ├─ 连招计时 > 0 且上一技 = 灵魂斩 SyphonStrike 且等级≥26 → 显示 噬魂
  ├─ 连招计时 > 0 且上一技 = 重劈 HardSlash   且等级≥2  → 显示 灵魂斩
  └─ 否则 → 显示 重劈（连招起手）
```

其他典型模式：

- **等级过滤**：未到解锁等级时退回低级技能。
- **Buff 驱动**：过热时「热量爆发→热力冲击」、舞者连击 Buff 触发强化技。
- **量谱驱动**：忍者忍术、武僧印等按职业量谱选择。
- **`CalcBestAction` 择优**：多段能力在 CD 间自动挑优先级最高的显示。

### 4.7 缓存模块 — `CustomComboCache.cs`

| 缓存 | 失效策略 | 内容 |
|---|---|---|
| `statusCache` | **每帧清空**（`Framework.Update`） | Buff 查询结果 |
| `cooldownCache` | **每帧清空** | 技能冷却（直读 `ActionManager` 冷却组） |
| `cooldownGroupCache` | 永久 | Action → CooldownGroup（查 Lumina 表） |
| `jobGaugeCache` | 永久 | 职业量谱对象引用 |
| `chargesCache` | 永久 | 技能在当前/满级的最大充能数 |

设计意图：连招判定在**每次图标解析时都会跑**，高频路径必须命中缓存；易变状态每帧失效保证正确性。

### 4.8 冷却数据 — `CooldownData.cs`

与游戏内部冷却结构 `LayoutKind.Explicit` 内存对齐的结构体，派生计算：

- `Available` / `IsCooldown` / `RemainingCharges`（充能技能可用性）
- `CooldownRemaining` / `TotalCooldownRemaining`
- `BaseCooldown` / `TotalBaseCooldown`（经攻速/咏唱速度修正）

被 `CalcBestAction` 优先级算法使用。

### 4.9 地址解析 — `PluginAddressResolver.cs`

- `ComboTimer`：直接取 `ActionManager.Instance()->Combo` 字段地址；`LastComboMove = ComboTimer + 0x4`。
- `IsActionIdReplaceable`：特征码 `40 53 48 83 EC 20 8B D9 ...` 扫描。

（另有历史文件 `IconReplacerAddressResolver.cs`，功能已被上述取代，属遗留代码。）

### 4.10 配置模块 — `PluginConfiguration.cs`

实现 `IPluginConfiguration`，JSON 持久化到 Dalamud 配置目录：

| 配置项 | 说明 |
|---|---|
| `EnabledActions` | 已启用预设的 `HashSet`（核心开关集合） |
| `EnablePlugin` | 插件总开关 |
| `CurrentJobTab` / `AutoJobChange` | 配置界面当前职业页 / 自动切换 |
| `EnableIconRecoloring` / `ColoringMethod` | 热键图标重着色总开关与全局算法 |
| `ComboTints` / `ComboTintMethods` | 每条连招的自定义颜色（0xAARRGGBB）与算法覆盖 |
| UI 偏好 | `BigJobIcons`、`BigComboIcons`、`HideChildren`、`HideIcons`… |

静态构造时一次性把全部枚举的 `ConflictingCombos` / `ParentCombo` 特征建成字典，供 UI 做互斥与依赖联动。

### 4.11 界面模块 — `Interface/`

| 文件 | 职责 |
|---|---|
| `ConfigWindow.cs`（约 965 行） | 主窗口：**Combos Tab**（左侧职业图标栏 + 右侧按 Section 分组的预设复选框、图标示意、Tint 取色器）与 **Settings Tab**（总开关、自动切页、图标大小、重着色设置等） |
| `OneTimeModal.cs` | 首次启动说明弹窗 |
| `Changelog.cs` | 更新日志数据 |

UI 与逻辑解耦：界面只读写 `PluginConfiguration`，不参与连招判定。

---

## 5. 模块分层框图（静态结构）

```mermaid
flowchart TB
    subgraph L1["表现层 Interface"]
        CW["ConfigWindow<br/>职业页 / 预设复选 / 取色器"]
        OM["OneTimeModal 首次弹窗"]
        CL["Changelog 更新日志"]
    end

    subgraph L2["接入层"]
        EP["XIVComboPlugin 入口<br/>命令 / 生命周期"]
        IR["IconReplacer<br/>GetIcon Hook + PreDraw 着色"]
    end

    subgraph L3["领域层（连招逻辑）"]
        CB["CustomCombo 基类<br/>TryInvoke 门禁 + 工具 API"]
        P1["CustomComboPreset 预设枚举"]
        AT["Attributes 元数据"]
        J1["Combos 职业实现<br/>PLD WAR DRK GNB ..."]
    end

    subgraph L4["基础设施层"]
        CC["CustomComboCache 缓存"]
        CD["CooldownData 冷却模型"]
        AR["PluginAddressResolver 特征码"]
        CF["PluginConfiguration 配置持久化"]
        SV["Service 服务定位器"]
    end

    subgraph L5["外部依赖"]
        DL["Dalamud API"]
        CS["FFXIVClientStructs"]
        LU["Lumina Excel 数据表"]
    end

    L1 --> L2
    L1 --> CF
    L2 --> L3
    L3 --> L4
    L4 --> L5
    L2 --> L5
```

---

## 6. 关键设计要点小结

1. **数据驱动的扩展方式**：新增一条连招 = 在 `CustomComboPreset` 加枚举项（挂 Attribute）+ 在 `Combos/XX.cs` 写一个 `CustomCombo` 子类；`IconReplacer` 反射自动装载，无需手动注册。
2. **双层开关**：`EnablePlugin` 总闸 + `EnabledActions` 单条开关；编号 `< 100` 的占位预设恒为启用（`IsEnabled` 特判）。
3. **判定发生在「图标解析」而非「按键注入」**：插件改写的是游戏查询「这个按钮此刻该是什么技能」的返回值，因此对键鼠/手柄/宏一视同仁，本身不产生输入。
4. **失败安全**：Hook 内全量 try/catch；卸载时恢复着色、摘除 Hook 与命令。
5. **高频路径性能**：状态缓存按帧失效 + 静态数据永久缓存，避免每次解析重复查表。
6. **互斥与依赖**通过 Attribute 声明、UI 联动处理，保证用户不会启用逻辑冲突的组合。

---

## 7. 附：核心文件速查表

| 文件 | 角色 | 关键类型/成员 |
|---|---|---|
| `XIVComboPlugin.cs` | 插件入口 | `XIVCombo`, `OnCommand` |
| `IconReplacer.cs` | Hook 核心 | `GetIconDetour`, `OnActionBarPreDraw`, `IconColoringMethod` |
| `CustomCombo.cs` | 连招基类 | `TryInvoke`, `Invoke`, `CalcBestAction` |
| `CustomComboPreset.cs` | 预设枚举 | 约 60+ 功能项 + 职业 `Any` 占位 |
| `CustomComboCache.cs` | 状态缓存 | `GetStatus`, `GetCooldown`, `GetJobGauge` |
| `ComboAction.cs` | 返回值 | `ComboAction`, `ComboTint` |
| `CooldownData.cs` | CD 模型 | `Available`, `RemainingCharges` |
| `PluginConfiguration.cs` | 配置 | `EnabledActions`, `ComboTints` |
| `PluginAddressResolver.cs` | 地址 | `ComboTimer`, `IsActionIdReplaceable` |
| `Attributes/*.cs` | 元数据 | Info / Section / Conflicting / Parent / Icons / Tintable |
| `Combos/*.cs` | 职业逻辑 | 26+ 文件，64 个 `CustomCombo` 子类 |
| `Interface/ConfigWindow.cs` | 配置 UI | Combos Tab + Settings Tab |
