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
            Placeholder = 0, // 占位符
            DeathDesign = 2586; // 死影 Debuff（承伤+10%，30s 可延长至 60s）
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
// 【连招逻辑区】单体一键（v3 流程）
// 优先级：完满 > 附体期（牺牲→共融→虚⇄横交替）> 噬魂者/处刑者 > 暴食
//        > 连招推进 > 线首（死影 → 魂切 → 切裂）
// ============================================================================
internal class ReaperSingleKeyCombo : CustomCombo
{
    // 死影 Debuff 剩余低于该秒数时补死影（此时补延可吃满 60s 上限）
    private const float DeathDesignRefreshThreshold = 30f;

    // 热键入口：单体三连 + 噬魂者两技能 + 魂切
    private static bool IsEntryAction(uint actionID)
        => actionID is RPR.Slice or RPR.WaxingSlice or RPR.InfernalSlice
            or RPR.Gibbet or RPR.Gallows or RPR.SoulSlice;

    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.ReaperSingleKeyCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (!IsEntryAction(actionID))
            return actionID;

        var gauge = GetJobGauge<RPRGauge>();

        // —— ① 预备完满 → 完满（游戏侧 Communio→Perfectio 自动变换）——
        if (HasEffect(RPR.Buffs.PerfectioParata))
            return OriginalHook(RPR.Communio);

        // —— ② 附体期 ——
        if (HasEffect(RPR.Buffs.Enshrouded))
        {
            // 牺牲优先：共融会终结附体，之后 Oblatio 不再生效
            if (level >= RPR.Levels.Sacrificium &&
                HasEffect(RPR.Buffs.Oblatio) && IsCooldownUsable(RPR.Sacrificium))
                return OriginalHook(RPR.Gluttony); // 游戏侧：暴食 → 牺牲

            // 最后一格 Lemure Shroud → 共融收尾
            if (level >= RPR.Levels.Communio && gauge.LemureShroud <= 1)
                return OriginalHook(RPR.Communio);

            // 虚⇄横交替：有强化横收割→横收割，否则虚收割
            if (HasEffect(RPR.Buffs.EnhancedCrossReaping))
                return OriginalHook(RPR.CrossReaping);

            return OriginalHook(RPR.VoidReaping);
        }

        // —— ③ 噬魂者/处刑者（OriginalHook 自动升级处刑者版）——
        if (level >= RPR.Levels.SoulReaver &&
            (HasEffect(RPR.Buffs.SoulReaver) || HasEffect(RPR.Buffs.Executioner)))
        {
            if (HasEffect(RPR.Buffs.EnhancedGibbet))
                return OriginalHook(RPR.Gibbet);

            if (HasEffect(RPR.Buffs.EnhancedGallows))
                return OriginalHook(RPR.Gallows);

            return OriginalHook(RPR.Gibbet); // 无强化默认断头台
        }

        // —— ④ 暴食：魂槽足够且 CD 就绪（赠 2 层处刑者，下一按自动回到 ③）——
        if (level >= RPR.Levels.Gluttony && gauge.Soul >= 50 &&
            HasTarget() && TargetIsEnemy() && IsCooldownUsable(RPR.Gluttony))
            return OriginalHook(RPR.Gluttony);

        // —— ⑤ 连招中途先打完当前线 ——
        if (comboTime > 0)
        {
            if (lastComboMove == RPR.WaxingSlice && level >= RPR.Levels.InfernalSlice)
                return RPR.InfernalSlice;

            if (lastComboMove == RPR.Slice && level >= RPR.Levels.WaxingSlice)
                return RPR.WaxingSlice;
        }

        // —— ⑥ 线首按序：死影 → 魂切 → 切裂 ——
        if (HasTarget() && TargetIsEnemy())
        {
            var design = FindTargetEffect(RPR.Debuffs.DeathDesign);
            if (design is null || design.RemainingTime < DeathDesignRefreshThreshold)
                return RPR.ShadowOfDeath;
        }

        if (level >= RPR.Levels.SoulSlice && gauge.Soul < 50 && GetRemainingCharges(RPR.SoulSlice) > 0)
            return RPR.SoulSlice;

        return RPR.Slice;
    }
}

// ============================================================================
// 【连招逻辑区】AOE 单键（与单体同构，差异仅在：
// 附体期收尾 Guillotine→阴森收割；噬魂者用 Guillotine；连招为旋镰两连）
// ============================================================================
internal class ReaperAoeSingleKeyCombo : CustomCombo
{
    private const float DeathDesignRefreshThreshold = 30f;

    // 热键入口：AOE 两连 + Guillotine + 魂镰
    private static bool IsEntryAction(uint actionID)
        => actionID is RPR.SpinningScythe or RPR.NightmareScythe
            or RPR.Guillotine or RPR.SoulScythe;

    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.ReaperAoeSingleKeyCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (!IsEntryAction(actionID))
            return actionID;

        var gauge = GetJobGauge<RPRGauge>();

        // —— ① 预备完满 → 完满 ——
        if (HasEffect(RPR.Buffs.PerfectioParata))
            return OriginalHook(RPR.Communio);

        // —— ② 附体期 ——
        if (HasEffect(RPR.Buffs.Enshrouded))
        {
            if (level >= RPR.Levels.Sacrificium &&
                HasEffect(RPR.Buffs.Oblatio) && IsCooldownUsable(RPR.Sacrificium))
                return OriginalHook(RPR.Gluttony); // 游戏侧：暴食 → 牺牲

            if (level >= RPR.Levels.Communio && gauge.LemureShroud <= 1)
                return OriginalHook(RPR.Communio);

            // 游戏侧：Guillotine → 阴森收割
            return OriginalHook(RPR.Guillotine);
        }

        // —— ③ 噬魂者/处刑者 → Guillotine（处刑者版自动升级）——
        if (level >= RPR.Levels.SoulReaver &&
            (HasEffect(RPR.Buffs.SoulReaver) || HasEffect(RPR.Buffs.Executioner)))
            return OriginalHook(RPR.Guillotine);

        // —— ④ 暴食 ——
        if (level >= RPR.Levels.Gluttony && gauge.Soul >= 50 &&
            HasTarget() && TargetIsEnemy() && IsCooldownUsable(RPR.Gluttony))
            return OriginalHook(RPR.Gluttony);

        // —— ⑤ 连招中途先打完当前线 ——
        if (comboTime > 0 && lastComboMove == RPR.SpinningScythe && level >= RPR.Levels.NightmareScythe)
            return RPR.NightmareScythe;

        // —— ⑥ 线首按序：死影 → 魂镰 → 旋镰 ——
        if (HasTarget() && TargetIsEnemy())
        {
            var design = FindTargetEffect(RPR.Debuffs.DeathDesign);
            if (design is null || design.RemainingTime < DeathDesignRefreshThreshold)
                return RPR.ShadowOfDeath;
        }

        if (level >= RPR.Levels.SoulScythe && gauge.Soul < 50 && GetRemainingCharges(RPR.SoulScythe) > 0)
            return RPR.SoulScythe;

        return RPR.SpinningScythe;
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
