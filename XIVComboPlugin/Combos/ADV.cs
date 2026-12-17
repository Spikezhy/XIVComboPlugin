namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】ADV（通用冒险者）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 本文件仅提供职业数据常量（无独立连招类），连招逻辑可能在其他文件或未启用。
// ============================================================================
internal static class ADV
{
    /// <summary>基础职业课 ID（如格斗家之于武僧）</summary>
    public const byte ClassID = 0;
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 0;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        Provoke = 7533, // 挑衅
        Shirk = 7537, // 退避
        LowBlow = 7540, // 扫堂腿
        HeadGraze = 7551, // 击头
        Peloton = 7557, // 疾走
        Swiftcast = 7561, // 加速
        LucidDreaming = 7562, // 清醒梦
        AngelWhisper = 18317, // 天使低语
        VariantRaise2 = 29734; // 变体复活二式

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            Swiftcast = 167, // 加速
            Medicated = 49, // 用药
            Peloton = 1199; // 疾走
    }

    /// <summary>目标 Debuff 状态 ID：判断目标身上是否有流血/易伤等</summary>
    public static class Debuffs
    {
        public const ushort
            Placeholder = 0; // 占位符
    }

    /// <summary>解锁等级表：等级不够时不升级替换，避免低级号拿到高级技能</summary>
    public static class Levels
    {
        public const byte
            // Note that unlike class/job abilities, role actions are available even when level-synced below their
            // the level they are learned at.
            LowBlow = 12, // 扫堂腿
            Swiftcast = 18, // 加速
            VariantRaise2 = 90; // 变体复活二式
    }
}

// ============================================================================
// 【连招逻辑区】通用站位提示
//
// 热键入口：防护职业用清醒梦(7562)，其他职业用扫堂腿(7540)
// 显示规则（只根据当前技能的身位要求，与当前站位无关）：
//   · 背身技能 → ↓ (ArrowDown 66304)
//   · 侧身技能 → → (ArrowRight 66302)
//   · 侧背皆可 → ← (ArrowLeft 66301)
//   · 无身位要求 → × (Cross 66308)
// 着色：当前站位符合身位要求 → 绿底；不符合 → 橙底；无身位要求 → 不变色
// ============================================================================

internal class PositionalHintCombo : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.PositionalHintFeature;

    // 图标贴图 ID（IconsComboAttribute）
    private const uint IconArrowLeft = 66301;  // ← 侧背皆可
    private const uint IconArrowRight = 66302; // → 侧身
    private const uint IconArrowDown = 66304;  // ↓ 背身
    private const uint IconCross = 66308;      // × 无身位要求

    // 着色（0xAARRGGBB）
    private const uint TintCorrect = 0xB000CC00;   // 绿底
    private const uint TintIncorrect = 0xB0FF8800; // 橙底

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        // 热键入口：清醒梦(7562) 或 扫堂腿(7540)
        if (actionID != ADV.LucidDreaming && actionID != ADV.LowBlow)
            return actionID;

        // 判断当前技能的身位要求
        var requirement = GetPositionalRequirement(lastComboMove);

        // 根据身位要求选择图标
        uint icon;
        switch (requirement)
        {
            case PositionalType.Rear:
                icon = IconArrowDown;  // ↓ 背身
                break;
            case PositionalType.Flank:
                icon = IconArrowRight; // → 侧身
                break;
            case PositionalType.FlankOrRear:
                icon = IconArrowLeft;  // ← 侧背皆可
                break;
            default:
                icon = IconCross;      // × 无身位要求
                break;
        }

        // 无身位要求：只显示 ×，不着色
        if (requirement == PositionalType.None)
            return ComboAction.WithDisplay(actionID, null, icon);

        // 有身位要求：根据当前站位判断是否符合
        var pos = GetRelativePosition();
        var correct = requirement switch
        {
            PositionalType.Flank => pos == RelativePosition.Flank,
            PositionalType.Rear => pos == RelativePosition.Rear,
            PositionalType.FlankOrRear => pos is RelativePosition.Flank or RelativePosition.Rear,
            _ => true,
        };

        var tint = new ComboTint(correct ? TintCorrect : TintIncorrect, null);
        return ComboAction.WithDisplay(actionID, tint, icon);
    }

    /// <summary>
    /// 根据 lastComboMove 判断当前技能的身位要求。
    /// 目前只处理蝰蛇剑士的三段技能，其他职业可扩展。
    /// </summary>
    private static PositionalType GetPositionalRequirement(uint lastComboMove)
    {
        // 蝰蛇剑士三段
        return lastComboMove switch
        {
            // 迅皮刺线三段：侧刺/后刺
            VPR.FlankstingStrike => PositionalType.Flank,
            VPR.HindstingStrike => PositionalType.Rear,
            // 猎人刺线三段：侧破/后破
            VPR.FlanksbaneFang => PositionalType.Flank,
            VPR.HindsbaneFang => PositionalType.Rear,
            _ => PositionalType.None,
        };
    }
}

