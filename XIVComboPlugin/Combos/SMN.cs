using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】SMN（召唤师）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class SMN
{
    /// <summary>基础职业课 ID（如格斗家之于武僧）</summary>
    public const byte ClassID = 26;
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 27;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint

        Ruin = 163, // 毁坏
        Ruin2 = 172, // 毁坏二型
        Ruin3 = 3579, // 毁坏三型
        Ruin4 = 7426, // 毁坏四型
        Fester = 181, // 苦痛
        Painflare = 3578, // 痛苦核爆
        DreadwyrmTrance = 3581, // 邪龙冥想
        Deathflare = 3582, // 死亡核爆
        SummonBahamut = 7427, // 召唤巴哈姆特
        EnkindleBahamut = 7429, // 唤醒巴哈姆特
        Physick = 16230, // 医术
        EnergySyphon = 16510, // 能量虹吸
        Outburst = 16511, // 迸发
        EnkindlePhoenix = 16516, // 唤醒不死鸟
        EnergyDrain = 16508, // 能量汲取
        SummonCarbuncle = 25798, // 召唤宝石兽
        RadiantAegis = 25799, // 光辉护盾
        Aethercharge = 25800, // 以太充能
        SearingLight = 25801, // 灼热之光
        SummonRuby = 25802, // 召唤红宝石
        SummonTopaz = 25803, // 召唤黄宝石
        SummonEmerald = 25804, // 召唤绿宝石
        SummonIfrit = 25805, // 召唤伊弗利特
        SummonTitan = 25806, // 召唤泰坦
        SummonGaruda = 25807, // 召唤迦楼罗
        AstralFlow = 25822, // 星盘流动
        TriDisaster = 25826, // 三重灾难
        Rekindle = 25830, // 再燃
        SummonPhoenix = 25831, // 召唤不死鸟
        CrimsonCyclone = 25835, // 绯红旋风
        MountainBuster = 25836, // 山崩
        Slipstream = 25837, // 滑流
        SummonIfrit2 = 25838, // 召唤伊弗利特二式
        SummonTitan2 = 25839, // 召唤泰坦二式
        SummonGaruda2 = 25840, // 召唤迦楼罗二式
        CrimsonStrike = 25885, // 绯红强击
        Gemshine = 25883, // 宝石光辉
        PreciousBrilliance = 25884, // 珍贵光辉
        Necrosis = 36990, // 坏死
        SearingFlash = 36991, // 灼热闪
        SummonSolarBahamut = 36992, // 召唤日之巴哈姆特
        Sunflare = 36996, // 日耀爆
        LuxSolaris = 36997, // 日耀
        EnkindleSolarBahamut = 36998; // 唤醒日之巴哈姆特

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            Aetherflow = 304, // 以太泉
            FurtherRuin = 2701, // 强化毁坏
            SearingLight = 2703, // 灼热之光
            IfritsFavor = 2724, // 伊弗利特之眷
            GarudasFavor = 2725, // 迦楼罗之眷
            TitansFavor = 2853, // 泰坦之眷
            RubysGlimmer = 3873, // 红宝石微光
            LuxSolarisReady = 3874, // 日耀就绪
            CrimsonStrikeReady = 4403; // 绯红强击就绪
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
            SummonCarbuncle = 2, // 召唤宝石兽
            RadiantAegis = 2, // 光辉护盾
            Gemshine = 6, // 宝石光辉
            EnergyDrain = 10, // 能量汲取
            Fester = 10, // 苦痛
            PreciousBrilliance = 26, // 珍贵光辉
            Painflare = 40, // 痛苦核爆
            EnergySyphon = 52, // 能量虹吸
            Ruin3 = 54, // 毁坏三型
            Ruin4 = 62, // 毁坏四型
            SearingLight = 66, // 灼热之光
            EnkindleBahamut = 70, // 唤醒巴哈姆特
            Rekindle = 80, // 再燃
            ElementalMastery = 86, // 元素精通
            SummonPhoenix = 80, // 召唤不死鸟
            Necrosis = 92, // 坏死
            SummonSolarBahamut = 100, // 召唤日之巴哈姆特
            LuxSolaris = 100; // 日耀
    }
}

// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class SummonerFester : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.SummonerEDFesterFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == SMN.Fester || actionID == SMN.Necrosis)
        {
            var gauge = GetJobGauge<SMNGauge>();

            if (level >= SMN.Levels.EnergyDrain && !gauge.HasAetherflowStacks)
                return SMN.EnergyDrain;
        }

        return actionID;
    }
}

internal class SummonerPainflare : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.SummonerESPainflareFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == SMN.Painflare)
        {
            var gauge = GetJobGauge<SMNGauge>();

            if (level >= SMN.Levels.EnergySyphon && !gauge.HasAetherflowStacks)
                return SMN.EnergySyphon;

            if (level >= SMN.Levels.EnergyDrain && !gauge.HasAetherflowStacks)
                return SMN.EnergyDrain;

            if (level < SMN.Levels.Painflare)
                return SMN.Fester;
        }

        return actionID;
    }
}

internal class SummonerLuxSolarisFeature : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.SummonerSummonLuxSolarisFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID is SMN.SummonBahamut or SMN.SummonSolarBahamut)
        {
            if (HasEffect(SMN.Buffs.LuxSolarisReady))
                return SMN.LuxSolaris;
        }

        return actionID;
    }
}