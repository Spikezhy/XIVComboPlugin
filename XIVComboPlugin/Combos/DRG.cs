using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】DRG（龙骑士）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class DRG
{
    /// <summary>基础职业课 ID（如格斗家之于武僧）</summary>
    public const byte ClassID = 4;
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 22;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        // Single Target
        TrueThrust = 75, // 精准刺
        VorpalThrust = 78, // 贯穿刺
        Disembowel = 87, // 开膛枪
        FullThrust = 84, // 直刺
        ChaosThrust = 88, // 混沌刺
        WheelingThrust = 3556, // 回旋枪
        FangAndClaw = 3554, // 牙咬
        HeavensThrust = 25771, // 天国刺
        ChaoticSpring = 25772, // 混沌之春
        RaidenThrust = 16479, // 雷龙穿刺
        LanceBarrage = 36954, // 长枪齐射
        SpiralBlow = 36955, // 螺旋击
        Drakesbane = 36952, // 龙血终结
        // AoE
        DoomSpike = 86, // 龙息
        SonicThrust = 7397, // 音速刺
        CoerthanTorment = 16477, // 库尔札斯折磨
        DraconianFury = 25770, // 龙神狂怒
        // Combined
        Geirskogul = 3555, // 吉尔伽洛什
        Nastrond = 7400, // 纳斯特隆德
        // Jumps
        Jump = 92, // 跳跃
        SpineshatterDive = 95, // 碎脊
        DragonfireDive = 96, // 龙炎冲
        HighJump = 16478, // 高跳
        MirageDive = 7399, // 幻象冲
        // Dragon
        Stardiver = 16480, // 星陨
        WyrmwindThrust = 25773, // 龙风刺
        RiseOfTheDragon = 36953, // 龙升
        Starcross = 36956, // 星蚀
        // Buff abilities
        LanceCharge = 85, // 长枪冲锋
        DragonSight = 7398, // 龙眼远视
        BattleLitany = 3557; // 战斗诗

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            SharperFangAndClaw = 802, // 锐利牙咬
            EnhancedWheelingThrust = 803, // 强化回旋枪
            DiveReady = 1243, // 俯冲就绪
            DraconianFire = 1863, // 龙神之火
            PowerSurge = 2720, // 力量涌动
            NastrondReady = 3844, // 纳斯特隆德就绪
            Dragonsflight = 3845, // 龙神飞行
            StarcrossReady = 3846; // 星蚀就绪
    }

    /// <summary>目标 Debuff 状态 ID：判断目标身上是否有流血/易伤等</summary>
    public static class Debuffs
    {
        public const ushort
            ChaosThrust = 118, // 混沌刺
            ChaoticSpring = 2719; // 混沌之春
    }

    /// <summary>解锁等级表：等级不够时不升级替换，避免低级号拿到高级技能</summary>
    public static class Levels
    {
        public const byte
            VorpalThrust = 4, // 贯穿刺
            Disembowel = 18, // 开膛枪
            FullThrust = 26, // 直刺
            SpineshatterDive = 45, // 碎脊
            DragonfireDive = 50, // 龙炎冲
            ChaosThrust = 50, // 混沌刺
            BattleLitany = 52, // 战斗诗
            HeavensThrust = 86, // 天国刺
            ChaoticSpring = 86, // 混沌之春
            FangAndClaw = 56, // 牙咬
            WheelingThrust = 58, // 回旋枪
            Geirskogul = 60, // 吉尔伽洛什
            SonicThrust = 62, // 音速刺
            Drakesbane = 64, // 龙血终结
            DragonSight = 66, // 龙眼远视
            MirageDive = 68, // 幻象冲
            LifeOfTheDragon = 70, // 龙神之命
            CoerthanTorment = 72, // 库尔札斯折磨
            HighJump = 74, // 高跳
            RaidenThrust = 76, // 雷龙穿刺
            Stardiver = 80, // 星陨
            WyrmwindThrust = 90, // 龙风刺
            RiseOfTheDragon = 92, // 龙升
            Starcross = 100; // 星蚀
    }
}

// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class DragoonCoerthanTorment : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.DrgAny;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == DRG.CoerthanTorment)
        {
            if (IsEnabled(CustomComboPreset.DragoonCoerthanTormentCombo))
            {
                if (comboTime > 0)
                {
                    if (lastComboMove == DRG.SonicThrust && level >= DRG.Levels.CoerthanTorment)
                        return DRG.CoerthanTorment;

                    if ((lastComboMove == DRG.DoomSpike || lastComboMove == DRG.DraconianFury) && level >= DRG.Levels.SonicThrust)
                        return DRG.SonicThrust;
                }

                // Draconian Fury
                return OriginalHook(DRG.DoomSpike);
            }
        }

        return actionID;
    }
}

internal class DragoonSingleTargetThrust : CustomCombo
{
    // 龙枪 buff（开膛枪 PowerSurge/力量涌动）剩余低于该秒数时，切回混沌线补 buff
    private const float PowerSurgeRefreshThreshold = 12f;

    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.DrgAny;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID != DRG.ChaosThrust && actionID != DRG.ChaoticSpring &&
            actionID != DRG.FullThrust && actionID != DRG.HeavensThrust)
            return actionID;

        var fullOn = IsEnabled(CustomComboPreset.DragoonFullThrustCombo);
        var chaosOn = IsEnabled(CustomComboPreset.DragoonChaosThrustCombo);
        if (!fullOn && !chaosOn)
            return actionID;

        // 连招收尾：牙咬/回旋枪 之后接 云蒸龙变（两条线共用）
        if (level >= DRG.Levels.Drakesbane &&
            (lastComboMove == DRG.WheelingThrust || lastComboMove == DRG.FangAndClaw))
            return DRG.Drakesbane; // 龙牙龙爪2云蒸龙变

        // —— 路径选择 ——
        // 连招中途先打完当前线，避免中途断连；起手/二段时按龙枪 buff 决定走哪条线。
        // 双开关都开 = 单键自动切换；只开一个 = 固定该线（且仅对应按钮生效）。
        var midFullChain = lastComboMove == DRG.VorpalThrust || lastComboMove == DRG.LanceBarrage ||
                           lastComboMove == DRG.FullThrust || lastComboMove == DRG.HeavensThrust;
        var midChaosChain = lastComboMove == DRG.Disembowel || lastComboMove == DRG.SpiralBlow ||
                            lastComboMove == DRG.ChaosThrust || lastComboMove == DRG.ChaoticSpring;

        bool useChaos;
        if (midFullChain && comboTime > 0)
        {
            useChaos = false;
        }
        else if (midChaosChain && comboTime > 0)
        {
            useChaos = true;
        }
        else if (fullOn && chaosOn)
        {
            // 单键：读龙枪 buff（Disembowel 施加的 PowerSurge）剩余时间
            // 缺失或 < 6s → 混沌线补 buff；否则 → 直刺线打输出
            var surge = FindEffect(DRG.Buffs.PowerSurge);
            useChaos = surge is null || surge.RemainingTime < PowerSurgeRefreshThreshold;
        }
        else if (chaosOn)
        {
            if (actionID != DRG.ChaosThrust && actionID != DRG.ChaoticSpring)
                return actionID;
            useChaos = true;
        }
        else
        {
            if (actionID != DRG.FullThrust && actionID != DRG.HeavensThrust)
                return actionID;
            useChaos = false;
        }

        if (useChaos)
        {
            // —— 混沌线：补龙枪 buff ——
            if ((lastComboMove == DRG.ChaosThrust || lastComboMove == DRG.ChaoticSpring) &&
                level >= DRG.Levels.WheelingThrust)
                return OriginalHook(DRG.WheelingThrust); // 樱花缭乱2龙尾大回旋

            if ((lastComboMove == DRG.Disembowel || lastComboMove == DRG.SpiralBlow) &&
                level >= DRG.Levels.ChaosThrust)
                return OriginalHook(DRG.ChaosThrust); // 螺旋击2樱花缭乱

            if ((lastComboMove == DRG.TrueThrust || lastComboMove == DRG.RaidenThrust) &&
                level >= DRG.Levels.Disembowel)
                return OriginalHook(DRG.Disembowel); // 精准刺&龙眼雷电2开膛枪&螺旋击

            return (OriginalHook(DRG.TrueThrust), GetTint(CustomComboPreset.DragoonChaosThrustCombo));
        }
        else
        {
            // —— 直刺线：打输出 ——
            if ((lastComboMove == DRG.FullThrust || lastComboMove == DRG.HeavensThrust) &&
                level >= DRG.Levels.FangAndClaw)
                return OriginalHook(DRG.FangAndClaw); // 直刺&苍穹刺2龙牙龙爪

            if ((lastComboMove == DRG.VorpalThrust || lastComboMove == DRG.LanceBarrage) &&
                level >= DRG.Levels.FullThrust)
                return OriginalHook(DRG.FullThrust); // 前冲刺&贯通刺2直刺&苍穹刺

            if ((lastComboMove == DRG.TrueThrust || lastComboMove == DRG.RaidenThrust) &&
                level >= DRG.Levels.VorpalThrust)
                return OriginalHook(DRG.VorpalThrust); // 精准刺&龙眼雷电2贯通刺&前冲刺

            return (OriginalHook(DRG.TrueThrust), GetTint(CustomComboPreset.DragoonFullThrustCombo));
        }
    }
}
