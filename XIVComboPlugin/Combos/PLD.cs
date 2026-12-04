namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】PLD（骑士）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class PLD
{
    /// <summary>基础职业课 ID（如格斗家之于武僧）</summary>
    public const byte ClassID = 1;
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 19;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        // Single Target
        FastBlade = 9, // 重劈
        RiotBlade = 15, // 盾锋
        RageOfHalone = 21, // 哈隆之怒
        RoyalAuthority = 3539, // 王权剑
        HolySpirit = 7384, // 神圣
        Atonement = 16460, // 赎罪
        Supplication = 36918, // 祈愿
        Sepulchre = 36919, // 墓穴

        // AoE
        TotalEclipse = 7381, // 全蚀
        Prominence = 16457, // 光辉
        HolyCircle = 16458, // 神圣环

        // oGCDs
        CircleOfScorn = 23, // 厄运裁决
        SpiritsWithin = 29, // 心灵天地
        Expiacion = 25747, // 偿罪

        // Confiteor combo
        Confiteor = 16459, // 悔罪
        BladeOfFaith = 25748, // 信念之刃
        BladeOfTruth = 25749, // 真实之刃
        BladeOfValor = 25750, // 勇气之刃
        BladeOfHonor = 36922, // 荣誉之刃

        // Cooldowns
        FightOrFlight = 20, // 战意
        Requiescat = 7383, // 安魂
        Imperator = 36921, // 帝王
        GoringBlade = 3538, // 沥血剑

        // Utility
        ShieldBash = 16, // 盾牌强击
        ShieldLob = 24, // 盾投
        IronWill = 28, // 铁壁
        IronWillRemoval = 32065, // 铁壁解除
        Clemency = 3541; // 慈爱

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            FightOrFlight = 76, // 战意
            IronWill = 79, // 铁壁
            Requiescat = 1368, // 安魂
            DivineMight = 2673, // 神威
            GoringBladeReady = 3847, // 沥血剑就绪
            AtonementReady = 1902, // 赎罪就绪
            SupplicationReady = 3827, // 祈愿就绪
            SepulchreReady = 3828, // 墓穴就绪
            ConfiteorReady = 3019, // 悔罪就绪
            BladeOfHonorReady = 3831; // 荣誉之刃就绪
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
            FightOrFlight = 2, // 战意
            RiotBlade = 4, // 盾锋
            IronWill = 10, // 铁壁
            ShieldBash = 10, // 盾牌强击
            SpiritsWithin = 30, // 心灵天地
            RageOfHalone = 26, // 哈隆之怒
            Prominence = 40, // 光辉
            CircleOfScorn = 50, // 厄运裁决
            GoringBlade = 54, // 沥血剑
            RoyalAuthority = 60, // 王权剑
            HolySpirit = 64, // 神圣
            Requiescat = 68, // 安魂
            HolyCircle = 72, // 神圣环
            Atonement = 76, // 赎罪
            Confiteor = 80, // 悔罪
            Expiacion = 86, // 偿罪
            BladeOfFaith = 90, // 信念之刃
            Imperator = 96, // 帝王
            BladeOfHonor = 100; // 荣誉之刃
    }
}

// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class PaladinRoyalAuthority : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.PldAny;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == PLD.RageOfHalone || actionID == PLD.RoyalAuthority)
        {
            if (IsEnabled(CustomComboPreset.PaladinRoyalAuthorityCombo))
            {
                if (lastComboMove == PLD.RiotBlade && level >= PLD.Levels.RageOfHalone)
                    return OriginalHook(PLD.RageOfHalone);

                if (lastComboMove == PLD.FastBlade && level >= PLD.Levels.RiotBlade)
                    return PLD.RiotBlade;

                return PLD.FastBlade;
            }
        }

        return actionID;
    }
}

internal class PaladinProminence : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.PldAny;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == PLD.Prominence)
        {
            if (IsEnabled(CustomComboPreset.PaladinProminenceCombo))
            {
                if (lastComboMove == PLD.TotalEclipse && level >= PLD.Levels.Prominence)
                    return PLD.Prominence;

                return PLD.TotalEclipse;
            }
        }

        return actionID;
    }
}

internal class PaladinRequiescat : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.PldAny;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == PLD.Requiescat || actionID == PLD.Imperator)
        {
            var requiescat = GetCooldown(PLD.Requiescat);

            if (level >= PLD.Levels.Confiteor && IsEnabled(CustomComboPreset.PaladinRequiescatConfiteorFeature))
            {
                if (HasEffect(PLD.Buffs.BladeOfHonorReady))
                    return PLD.BladeOfHonor;

                var original = OriginalHook(PLD.Confiteor);
                if (original != PLD.Confiteor)
                    return original;

                if (HasEffect(PLD.Buffs.ConfiteorReady))
                    return PLD.Confiteor;
            }

            // This captures any remaining charges of Requiescat after the Confiteor combo above, which only happens
            // when the player is under the level for the full 4-part Confiteor combo (level 90), or if they somehow
            // break the combo.
            if (IsEnabled(CustomComboPreset.PaladinRequiescatConfiteorFeature) &&
                level >= PLD.Levels.Requiescat && HasEffect(PLD.Buffs.Requiescat))
                return PLD.HolySpirit;
        }

        return actionID;
    }
}
