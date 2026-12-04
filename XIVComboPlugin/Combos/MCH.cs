using System;

using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】MCH（机械师）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class MCH
{
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 31;

    public const uint
        // Single target
        CleanShot = 2873, // 直击弹
        HeatedCleanShot = 7413, // 过热直击弹
        SplitShot = 2866, // 分裂弹
        HeatedSplitShot = 7411, // 过热分裂弹
        SlugShot = 2868, // 追踪弹
        HeatedSlugshot = 7412, // 过热追踪弹
        // Charges
        GaussRound = 2874, // 高斯圆舞
        Ricochet = 2890, // 弹跳
        DoubleCheck = 36979, // 双重确认
        Checkmate = 36980, // 将军
        // AoE
        SpreadShot = 2870, // 扩散射击
        AutoCrossbow = 16497, // 自动弩
        Scattergun = 25786, // 散弹
        // Rook
        RookAutoturret = 2864, // 城堡自动炮塔
        RookOverdrive = 7415, // 城堡超载
        AutomatonQueen = 16501, // 自动女王
        QueenOverdrive = 16502, // 女王超载
        // Other
        Wildfire = 2878, // 野火
        Detonator = 16766, // 雷管
        Hypercharge = 17209, // 超量充能
        BarrelStabilizer = 7414, // 枪管稳定器
        HeatBlast = 7410, // 热冲击
        BlazingShot = 36978, // 炽烈弹
        HotShot = 2872, // 热弹
        Drill = 16498, // 钻头
        Bioblaster = 16499, // 生物炸弹
        AirAnchor = 16500, // 空气锚
        Chainsaw = 25788, // 链锯
        Excavator = 36981, // 掘矿机
        FullMetal = 36982; // 全金属

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            Overheat = 2688, // 过热
            HyperchargeReady = 3864, // 超量充能就绪
            ExcavatorReady = 3865, // 掘矿机就绪
            FullMetalPrepared = 3866; // 全金属就绪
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
            SlugShot = 2, // 追踪弹
            GaussRound = 15, // 高斯圆舞
            CleanShot = 26, // 直击弹
            Hypercharge = 30, // 超量充能
            HeatBlast = 35, // 热冲击
            RookOverdrive = 40, // 城堡超载
            Wildfire = 45, // 野火
            Ricochet = 50, // 弹跳
            AutoCrossbow = 52, // 自动弩
            HeatedSplitShot = 54, // 过热分裂弹
            Drill = 58, // 钻头
            HeatedSlugshot = 60, // 过热追踪弹
            HeatedCleanShot = 64, // 过热直击弹
            BarrelStabilizer = 66, // 枪管稳定器
            BlazingShot = 68, // 炽烈弹
            ChargedActionMastery = 74, // 充能动作精通
            AirAnchor = 76, // 空气锚
            QueenOverdrive = 80, // 女王超载
            Chainsaw = 90, // 链锯
            DoubleCheck = 92, // 双重确认
            CheckMate = 92, // 将军
            Excavator = 96, // 掘矿机
            FullMetal = 100; // 全金属
    }
}

// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class MachinistCleanShot : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.MachinistMainCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == MCH.CleanShot || actionID == MCH.HeatedCleanShot)
        {
            if (comboTime > 0)
            {
                if (lastComboMove == MCH.SlugShot && level >= MCH.Levels.CleanShot)
                    // Heated
                    return OriginalHook(MCH.CleanShot);

                if (lastComboMove == MCH.SplitShot && level >= MCH.Levels.SlugShot)
                    // Heated
                    return OriginalHook(MCH.SlugShot);
            }
            // Heated
            return OriginalHook(MCH.SplitShot);
        }

        return actionID;
    }
}

// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class MachinistSpreadShot : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.MachinistSpreadShotFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == MCH.SpreadShot || actionID == MCH.Scattergun)
        {
            var gauge = GetJobGauge<MCHGauge>();

            if (level >= MCH.Levels.AutoCrossbow && gauge.IsOverheated)
                return MCH.AutoCrossbow;
        }

        return actionID;
    }
}

// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class MachinistHyperchargeCombo : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.MachinistHypercomboFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == MCH.Hypercharge)
        {
            var gauge = GetJobGauge<MCHGauge>();

            if (level >= MCH.Levels.HeatBlast && gauge.IsOverheated)
                return OriginalHook(MCH.HeatBlast);
        }

        return actionID;
    }
}
