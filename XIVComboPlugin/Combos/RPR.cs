using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】RPR（钐镰客）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class RPR
{
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 39;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        // Single Target
        Slice = 24373, // 切裂
        WaxingSlice = 24374, // 蜡切
        InfernalSlice = 24375, // 地狱斩
        // AoE
        SpinningScythe = 24376, // 旋镰
        NightmareScythe = 24377, // 噩梦镰
        // Soul Reaver
        Gibbet = 24382, // 断头台
        Gallows = 24383, // 绞刑架
        Guillotine = 24384, // 断头台
        BloodStalk = 24389, // 血茎
        UnveiledGibbet = 24390, // 揭示断头台
        UnveiledGallows = 24391, // 揭示绞刑架
        GrimSwathe = 24392, // 阴森横扫
        Gluttony = 24393, // 暴食
        // Generators
        SoulSlice = 24380, // 魂切
        SoulScythe = 24381, // 魂镰
        // Sacrifice
        ArcaneCircle = 24405, // 秘环
        PlentifulHarvest = 24385, // 丰收
        // Shroud
        Enshroud = 24394, // 附体
        Communio = 24398, // 共融
        VoidReaping = 24395, // 虚收割
        CrossReaping = 24396, // 横收割
        GrimReaping = 24397, // 阴森收割
        LemuresSlice = 24399, // 夜叉切
        LemuresScythe = 24400, // 夜叉镰
        Sacrificium = 36969, // 牺牲
        Perfectio = 36973, // 完满
        // Misc
        ShadowOfDeath = 24378, // 死影
        Harpe = 24386, // 镰
        Soulsow = 24387, // 灵魂播种
        HarvestMoon = 24388, // 收获月
        HellsIngress = 24401, // 地狱入口
        HellsEgress = 24402, // 地狱出口
        Regress = 24403; // 回归

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            EnhancedHarpe = 2845, // 强化镰
            SoulReaver = 2587, // 噬魂者
            Executioner = 3858, // 处刑者
            EnhancedGibbet = 2588, // 强化断头台
            EnhancedGallows = 2589, // 强化绞刑架
            EnhancedVoidReaping = 2590, // 强化虚收割
            EnhancedCrossReaping = 2591, // 强化横收割
            ImmortalSacrifice = 2592, // 不朽牺牲
            Enshrouded = 2593, // 附体中
            Soulsow = 2594, // 灵魂播种
            Threshold = 2595, // 门槛
            Oblatio = 3857, // 奉献
            PerfectioOcculta = 3859, // 隐秘完满
            PerfectioParata = 3860; // 预备完满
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
            WaxingSlice = 5, // 蜡切
            HellsIngress = 20, // 地狱入口
            HellsEgress = 20, // 地狱出口
            SpinningScythe = 25, // 旋镰
            InfernalSlice = 30, // 地狱斩
            NightmareScythe = 45, // 噩梦镰
            BloodStalk = 50, // 血茎
            GrimSwathe = 55, // 阴森横扫
            SoulSlice = 60, // 魂切
            SoulScythe = 65, // 魂镰
            SoulReaver = 70, // 噬魂者
            Regress = 74, // 回归
            Gluttony = 76, // 暴食
            Enshroud = 80, // 附体
            Soulsow = 82, // 灵魂播种
            HarvestMoon = 82, // 收获月
            EnhancedShroud = 86, // 强化附体
            LemuresScythe = 86, // 夜叉镰
            PlentifulHarvest = 88, // 丰收
            Communio = 90, // 共融
            Sacrificium = 92, // 牺牲
            Executioner = 96, // 处刑者
            Perfectio = 100; // 完满
    }
}

// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class ReaperSlice : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.ReaperSliceCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == RPR.InfernalSlice)
        {
            if (lastComboMove == RPR.WaxingSlice && level >= RPR.Levels.InfernalSlice)
                return RPR.InfernalSlice;

            if (lastComboMove == RPR.Slice && level >= RPR.Levels.WaxingSlice)
                return RPR.WaxingSlice;

            return RPR.Slice;
        }

        return actionID;
    }
}

internal class ReaperScythe : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.ReaperScytheCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == RPR.NightmareScythe)
        {
            if (lastComboMove == RPR.SpinningScythe && level >= RPR.Levels.NightmareScythe)
                return RPR.NightmareScythe;

            return RPR.SpinningScythe;
        }

        return actionID;
    }
}


internal class ReaperEnshroud : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.ReaperEnshroudCommunioFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == RPR.Enshroud)
        {
            var gauge = GetJobGauge<RPRGauge>();

                if (level >= RPR.Levels.Communio && gauge.EnshroudedTimeRemaining > 0 || HasEffect(RPR.Buffs.PerfectioParata))
                    return OriginalHook(RPR.Communio);
        }

        return actionID;
    }
}

internal class ReaperArcaneCircle : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.ReaperArcaneHarvestFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == RPR.ArcaneCircle)
        {
                if (level >= RPR.Levels.PlentifulHarvest && HasEffect(RPR.Buffs.ImmortalSacrifice))
                    return RPR.PlentifulHarvest;
        }

        return actionID;
    }
}


internal class ReaperHellsIngressEgress : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.ReaperRegressFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == RPR.HellsEgress || actionID == RPR.HellsIngress)
        {
            if (level >= RPR.Levels.Regress)
			{
				if (FindEffect(RPR.Buffs.Threshold) != null)
					return RPR.Regress;
			}
        }

        return actionID;
    }
}
