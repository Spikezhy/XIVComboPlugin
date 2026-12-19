using System;
using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】VPR（蝰蛇剑士）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不升级替换，避免低级号拿到高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class VPR
{
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 41;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        SteelFangs = 34606, // 钢牙
        ReavingFangs = 34607, // 夺牙
        HuntersSting = 34608, // 猎人刺
        SwiftskinsSting = 34609, // 迅皮刺
        FlankstingStrike = 34610, // 侧面刺击
        FlanksbaneFang = 34611, // 侧面破牙
        HindstingStrike = 34612, // 后刺击
        HindsbaneFang = 34613, // 后破牙

        SteelMaw = 34614, // 钢口
        ReavingMaw = 34615, // 夺口
        HuntersBite = 34616, // 猎人咬
        SwiftskinsBite = 34617, // 迅皮咬
        JaggedMaw = 34618, // 锯齿口
        BloodiedMaw = 34619, // 血口

        Vicewinder = 34620, // 恶缠
        HuntersCoil = 34621, // 猎人盘
        SwiftskinsCoil = 34622, // 迅皮盘
        VicePit = 34623, // 恶之渊
        HuntersDen = 34624, // 猎人巢
        SwiftskinsDen = 34625, // 迅皮巢

        SerpentsTail = 35920, // 蛇尾
        DeathRattle = 34634, // 死亡响尾
        LastLash = 34635, // 最后一击
        Twinfang = 35921, // 双牙
        Twinblood = 35922, // 双血
        TwinfangBite = 34636, // 双牙咬
        TwinfangThresh = 34638, // 双牙踩
        TwinbloodBite = 34637, // 双血咬
        TwinbloodThresh = 34639, // 双血踩

        UncoiledFury = 34633, // 解缠狂怒
        UncoiledTwinfang = 34644, // 解缠双牙
        UncoiledTwinblood = 34645, // 解缠双血

        SerpentsIre = 34647, // 蛇怒
        Reawaken = 34626, // 再醒
        FirstGeneration = 34627, // 第一世代
        SecondGeneration = 34628, // 第二世代
        ThirdGeneration = 34629, // 第三世代
        FourthGeneration = 34630, // 第四世代
        Ouroboros = 34631, // 衔尾蛇
        FirstLegacy = 34640, // 第一遗产
        SecondLegacy = 34641, // 第二遗产
        ThirdLegacy = 34642, // 第三遗产
        FourthLegacy = 34643, // 第四遗产

        WrithingSnap = 34632, // 扭咬
        Slither = 34646; // 滑行

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            FlankstungVenom = 3645, // 侧刺毒
            FlanksbaneVenom = 3646, // 侧破毒
            HindstungVenom = 3647, // 后刺毒
            HindsbaneVenom = 3648, // 后破毒
            GrimhuntersVenom = 3649, // 阴森猎人毒
            GrimskinsVenom = 3650, // 阴森皮毒
            HuntersVenom = 3657, // 猎人毒
            SwiftskinsVenom = 3658, // 迅皮毒
            FellhuntersVenom = 3659, // 凶猎人毒
            FellskinsVenom = 3660, // 凶皮毒
            PoisedForTwinfang = 3665, // 准备双牙
            PoisedForTwinblood = 3666, // 准备双血
            HuntersInstinct = 3668, // 猎人本能
            Swiftscaled = 3669, // 迅鳞
            Reawakened = 3670, // 再醒中
            ReadyToReawaken = 3671, // 准备再醒
            HonedSteel = 3672, // 磨钢
            HonedReavers = 3772; // 磨夺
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
            SteelFangs = 1, // 钢牙
            HuntersSting = 5, // 猎人刺
            ReavingFangs = 10, // 夺牙
            WrithingSnap = 15, // 扭咬
            SwiftskinsSting = 20, // 迅皮刺
            SteelMaw = 25, // 钢口
            Single3rdCombo = 30, // 单体第三连击
            ReavingMaw = 35, // 夺口
            Slither = 40, // 滑行
            HuntersBite = 40, // 猎人咬
            SwiftskinsBite = 45, // 迅皮咬
            AoE3rdCombo = 50, // 范围第三连击
            DeathRattle = 55, // 死亡响尾
            LastLash = 60, // 最后一击
            Vicewinder = 65, // 恶缠
            VicePit = 70, // 恶之渊
            TwinsSingle = 75, // 双体单体
            TwinsAoE = 80, // 双体范围
            UncoiledFury = 82, // 解缠狂怒
            SerpentsIre = 86, // 蛇怒
            EnhancedRattle = 88, // 强化响尾
            Reawaken = 90, // 再醒
            UncoiledTwins = 92, // 解缠双子
            Ouroboros = 96, // 衔尾蛇
            Legacies = 100; // 遗产
    }
}

// ============================================================================
// 【连招逻辑区】VPR 单体 / AoE 一键
//
// 基础连招（按量谱刀身高亮）：
//   · 左亮（磨钢）→ 钢牙线；右亮（磨夺）→ 夺牙线；都亮/都灭 → 固定钢牙
//   · 钢牙/夺牙 与后续二段、三段共用键位，由游戏自动变换，一键只回起手
//   · 再醒世代→遗产、蛇尾死亡响尾/最后一击 仍由一键处理
// ============================================================================

/// <summary>再醒世代进度（ST/AoE 共用）。</summary>
internal static class VprReawakenProgress
{
    private static bool active;
    private static int step;      // 0=一世代 … 3=四世代，4+=衔尾蛇
    private static uint lastShown;

    public static void Reset() => (active, step, lastShown) = (false, 0, 0);

    /// <summary>遗产就绪优先；遗产显示后消失 = 已消费，推进下一段世代。</summary>
    public static uint Next(byte level, Func<uint> originalHook, Func<bool> legacyReady)
    {
        if (!active)
        {
            active = true;
            step = 0;
            lastShown = 0;
        }

        if (level >= VPR.Levels.Legacies && legacyReady())
        {
            var tail = originalHook();
            if (tail is VPR.FirstLegacy or VPR.SecondLegacy or VPR.ThirdLegacy or VPR.FourthLegacy)
            {
                lastShown = tail;
                return tail;
            }
        }

        if (lastShown is VPR.FirstLegacy or VPR.SecondLegacy or VPR.ThirdLegacy or VPR.FourthLegacy)
        {
            step++;
            lastShown = 0;
        }

        var gen = step switch
        {
            0 => VPR.FirstGeneration,
            1 => VPR.SecondGeneration,
            2 => VPR.ThirdGeneration,
            3 => VPR.FourthGeneration,
            _ => level >= VPR.Levels.Ouroboros ? VPR.Ouroboros : VPR.FirstGeneration,
        };

        lastShown = gen;
        return gen;
    }
}

// ---------------------------------------------------------------------------
// 单体一键：热键放 钢牙 或 夺牙
// ---------------------------------------------------------------------------

internal class ViperSingleKeyCombo : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.ViperSingleKeyCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID != VPR.SteelFangs && actionID != VPR.ReavingFangs)
            return actionID;

        // ① 再醒：世代→遗产
        if (HasEffect(VPR.Buffs.Reawakened))
        {
            return VprReawakenProgress.Next(
                level,
                () => OriginalHook(VPR.SerpentsTail),
                IsLegacyReady);
        }

        VprReawakenProgress.Reset();

        // ② 蛇尾追击：死亡响尾
        if (OriginalHook(VPR.SerpentsTail) == VPR.DeathRattle && CanUseAction(VPR.DeathRattle))
            return VPR.DeathRattle;

        // ③ 基础连招：按段选起手，后续由游戏自动变换
        return OriginalHook(SelectStarter(level, comboTime, lastComboMove));
    }

    private static bool IsLegacyReady()
    {
        var t = OriginalHook(VPR.SerpentsTail);
        return t is VPR.FirstLegacy or VPR.SecondLegacy or VPR.ThirdLegacy or VPR.FourthLegacy;
    }

    /// <summary>
    /// 选钢牙/夺牙。lastComboMove 只判断现在在决定第几段；
    /// 每段返回值只由对应 buff 决定，不拿上次技能当结果。
    /// </summary>
    private static uint SelectStarter(byte level, float comboTime, uint lastComboMove)
    {
        if (level < VPR.Levels.ReavingFangs)
            return VPR.SteelFangs;

        // 连招已断 → 第一段
        if (comboTime <= 0)
            return SelectFirstHit();

        // 刚打完一段 → 用下一段的 buff 规则
        if (lastComboMove is VPR.SteelFangs or VPR.ReavingFangs)
            return SelectSecondHit();

        if (lastComboMove is VPR.HuntersSting or VPR.SwiftskinsSting)
            return SelectThirdHit();

        // 三段收尾后 / 其它 → 第一段
        return SelectFirstHit();
    }

    /// <summary>第一段：有磨夺→夺牙；有磨钢或都没有→钢牙（二者互斥）。</summary>
    private static uint SelectFirstHit()
    {
        var reaversOn = FindEffect(VPR.Buffs.HonedReavers) is { RemainingTime: > 0 };
        return reaversOn ? VPR.ReavingFangs : VPR.SteelFangs;
    }

    /// <summary>
    /// 第二段：猎人本能 / 迅鳞剩余时间，缺的算 0。
    /// 都没有→钢牙；猎人本能更短→钢牙；否则（迅鳞更短或相等）→夺牙。
    /// </summary>
    private static uint SelectSecondHit()
    {
        var instinctTime = FindEffect(VPR.Buffs.HuntersInstinct)?.RemainingTime ?? 0f;
        var swiftTime = FindEffect(VPR.Buffs.Swiftscaled)?.RemainingTime ?? 0f;

        if (instinctTime <= 0f && swiftTime <= 0f)
            return VPR.SteelFangs;

        return instinctTime < swiftTime ? VPR.SteelFangs : VPR.ReavingFangs;
    }

    /// <summary>第三段：刺毒（侧刺/后刺）→钢牙；破毒（侧破/后破）→夺牙。</summary>
    private static uint SelectThirdHit()
    {
        if (HasEffect(VPR.Buffs.FlanksbaneVenom) || HasEffect(VPR.Buffs.HindsbaneVenom))
            return VPR.ReavingFangs;

        return VPR.SteelFangs;
    }
}

// ---------------------------------------------------------------------------
// AoE 一键：热键放 钢口 或 夺口
// ---------------------------------------------------------------------------

internal class ViperAoeSingleKeyCombo : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.ViperAoeSingleKeyCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID != VPR.SteelMaw && actionID != VPR.ReavingMaw)
            return actionID;

        // ① 再醒
        if (HasEffect(VPR.Buffs.Reawakened))
        {
            return VprReawakenProgress.Next(
                level,
                () => OriginalHook(VPR.SerpentsTail),
                IsLegacyReady);
        }

        VprReawakenProgress.Reset();

        // ② 蛇尾追击：最后一击
        if (OriginalHook(VPR.SerpentsTail) == VPR.LastLash && CanUseAction(VPR.LastLash))
            return VPR.LastLash;

        // ③ 基础连招：按 buff 情况选段，钢牙→钢口、夺牙→夺口
        return OriginalHook(SelectStarter(level));
    }

    private static bool IsLegacyReady()
    {
        var t = OriginalHook(VPR.SerpentsTail);
        return t is VPR.FirstLegacy or VPR.SecondLegacy or VPR.ThirdLegacy or VPR.FourthLegacy;
    }

    /// <summary>
    /// 选钢口/夺口。按当前 buff 判段（不看上次技能）：
    /// 有阴森毒→第三段；有猎人本能/迅鳞→第二段；否则→第一段。
    /// </summary>
    private static uint SelectStarter(byte level)
    {
        if (level < VPR.Levels.ReavingMaw)
            return VPR.SteelMaw;

        // 第三段：阴森毒只存一个
        if (HasEffect(VPR.Buffs.GrimhuntersVenom) || HasEffect(VPR.Buffs.GrimskinsVenom))
            return SelectThirdHit();

        // 第二段：猎人本能 / 迅鳞
        if (HasEffect(VPR.Buffs.HuntersInstinct) || HasEffect(VPR.Buffs.Swiftscaled))
            return SelectSecondHit();

        // 第一段：磨夺 / 磨钢
        return SelectFirstHit();
    }

    /// <summary>第一段：有磨夺→夺口；有磨钢或都没有→钢口（二者互斥）。</summary>
    private static uint SelectFirstHit()
    {
        var reaversOn = FindEffect(VPR.Buffs.HonedReavers) is { RemainingTime: > 0 };
        return reaversOn ? VPR.ReavingMaw : VPR.SteelMaw;
    }

    /// <summary>
    /// 第二段：猎人本能 / 迅鳞剩余时间，缺的算 0。
    /// 都没有→钢口；本能更短→钢口；否则（迅鳞更短或相等）→夺口。
    /// </summary>
    private static uint SelectSecondHit()
    {
        var instinctTime = FindEffect(VPR.Buffs.HuntersInstinct)?.RemainingTime ?? 0f;
        var swiftTime = FindEffect(VPR.Buffs.Swiftscaled)?.RemainingTime ?? 0f;

        if (instinctTime <= 0f && swiftTime <= 0f)
            return VPR.SteelMaw;

        return instinctTime < swiftTime ? VPR.SteelMaw : VPR.ReavingMaw;
    }

    /// <summary>第三段：阴森猎人毒→钢口；阴森皮毒→夺口。</summary>
    private static uint SelectThirdHit()
    {
        if (HasEffect(VPR.Buffs.GrimskinsVenom))
            return VPR.ReavingMaw;

        return VPR.SteelMaw;
    }
}

// ---------------------------------------------------------------------------
// 恶缠/恶之渊一键：热键放 恶缠 或 恶之渊
// 二段按猎人本能/迅鳞剩余时间选盘或巢；续剑按猎人毒/迅皮毒出双牙/双血；
// 三段打二段没打的那个，三段后续剑同二段。
// ---------------------------------------------------------------------------

internal class ViperVicewinderCombo : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.ViperVicewinderCombo;

    /// <summary>二段选中的技能（盘/巢），用于三段取另一个。</summary>
    private static uint secondHit;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        var isSt = actionID == VPR.Vicewinder;
        var isAoe = actionID == VPR.VicePit;
        if (!isSt && !isAoe)
            return actionID;

        if (level < (isSt ? VPR.Levels.Vicewinder : VPR.Levels.VicePit))
            return actionID;

        // 续剑（二段/三段后）：猎人毒→双牙，迅皮毒→双血
        if (lastComboMove is VPR.HuntersCoil or VPR.SwiftskinsCoil
            or VPR.HuntersDen or VPR.SwiftskinsDen)
        {
            if (HasEffect(VPR.Buffs.HuntersVenom))
                return VPR.Twinfang;
            if (HasEffect(VPR.Buffs.SwiftskinsVenom))
                return VPR.Twinblood;
        }

        // 连招断了 → 回入口
        if (comboTime <= 0)
        {
            secondHit = 0;
            return actionID;
        }

        var hunters = isSt ? VPR.HuntersCoil : VPR.HuntersDen;
        var swiftskins = isSt ? VPR.SwiftskinsCoil : VPR.SwiftskinsDen;

        // 刚打完入口 → 二段
        if (lastComboMove == actionID)
        {
            secondHit = SelectSecondHit(hunters, swiftskins);
            return secondHit;
        }

        // 续剑已用 / 毒已消 → 三段打另一个
        if (secondHit != 0 && lastComboMove == secondHit)
            return secondHit == hunters ? swiftskins : hunters;

        // 三段已打 → 回入口
        if (secondHit != 0 && (lastComboMove == hunters || lastComboMove == swiftskins))
        {
            secondHit = 0;
            return actionID;
        }

        return actionID;
    }

    /// <summary>二段：猎人本能/迅鳞剩余时间，缺=0；都没有→猎人盘；本能更短→猎人盘；否则→迅皮盘。</summary>
    private static uint SelectSecondHit(uint hunters, uint swiftskins)
    {
        var instinctTime = FindEffect(VPR.Buffs.HuntersInstinct)?.RemainingTime ?? 0f;
        var swiftTime = FindEffect(VPR.Buffs.Swiftscaled)?.RemainingTime ?? 0f;

        if (instinctTime <= 0f && swiftTime <= 0f)
            return hunters;

        return instinctTime < swiftTime ? hunters : swiftskins;
    }
}

// ---------------------------------------------------------------------------
// 解缠狂怒一键：热键放 解缠狂怒
// 准备双牙→解缠双牙；准备双血→解缠双血
// ---------------------------------------------------------------------------

internal class ViperUncoiledFuryCombo : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.ViperUncoiledFuryCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID != VPR.UncoiledFury)
            return actionID;

        if (level < VPR.Levels.UncoiledFury)
            return actionID;

        // 续剑：准备双牙→解缠双牙；准备双血→解缠双血
        if (HasEffect(VPR.Buffs.PoisedForTwinfang))
            return VPR.UncoiledTwinfang;
        if (HasEffect(VPR.Buffs.PoisedForTwinblood))
            return VPR.UncoiledTwinblood;

        return VPR.UncoiledFury;
    }
}
