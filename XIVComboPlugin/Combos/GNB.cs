using System.Data.Common;
using Dalamud.Game.ClientState.JobGauge.Types;
using System;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】GNB（绝枪战士）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class GNB
{
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 37;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        KeenEdge = 16137, // 锐利刃
        NoMercy = 16138, // 无情
        BrutalShell = 16139, // 残酷壳
        DemonSlice = 16141, // 弑切
        RoyalGuard = 16142, // 王家守护
        LightningShot = 16143, // 闪电射击
        DangerZone = 16144, // 危险区
        SolidBarrel = 16145, // 固体桶
        GnashingFang = 16146, // 撕咬
        SavageClaw = 16147, // 野蛮爪
        DemonSlaughter = 16149, // 弑杀
        WickedTalon = 16150, // 邪爪
        SonicBreak = 16153, // 音爆破
        Trajectory = 36934, // 轨迹
        Continuation = 16155, // 连携
        JugularRip = 16156, // 颈脉撕裂
        AbdomenTear = 16157, // 腹部撕裂
        EyeGouge = 16158, // 剜眼
        BowShock = 16159, // 弓震
        BurstStrike = 16162, // 爆发击
        FatedCircle = 16163, // 命运之环
        Bloodfest = 16164, // 血祭
        Hypervelocity = 25759, // 超速
        DoubleDown = 25760, // 双倍下注
        RoyalGuardRemoval = 32068, // 王家守护解除
        FatedBrand = 36936, // 命运烙印
        ReignOfBeasts = 36937, // 兽王之治
        NobleBlood = 36938, // 高贵之血
        LionHeart = 36939; // 狮心

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            NoMercy = 1831, // 无情
            RoyalGuard = 1833, // 王家守护
            ReadyToRip = 1842, // 准备撕裂
            ReadyToTear = 1843, // 准备撕扯
            ReadyToGouge = 1844, // 准备剜目
            ReadyToBlast = 2686, // 准备爆破
            ReadyToFated = 3839, // 准备命运
            ReadyToReign = 3840, // 准备统治
            ReadyToBreak = 3886; // 准备破击
    }

    /// <summary>目标 Debuff 状态 ID：判断目标身上是否有流血/易伤等</summary>
    public static class Debuffs
    {
        public const ushort
            BowShock = 1838; // 弓震
    }

    /// <summary>解锁等级表：等级不够时不升级替换，避免低级号拿到高级技能</summary>
    public static class Levels
    {
        public const byte
            NoMercy = 2, // 无情
            BrutalShell = 4, // 残酷壳
            RoyalGuard = 10, // 王家守护
            DangerZone = 18, // 危险区
            SolidBarrel = 26, // 固体桶
            BurstStrike = 30, // 爆发击
            DemonSlaughter = 40, // 弑杀
            SonicBreak = 54, // 音爆破
            Trajectory = 56, // 轨迹
            GnashingFang = 60, // 撕咬
            BowShock = 62, // 弓震
            Continuation = 70, // 连携
            FatedCircle = 72, // 命运之环
            Bloodfest = 76, // 血祭
            EnhancedContinuation = 86, // 强化连携
            CartridgeCharge2 = 88, // 弹药充填二式
            DoubleDown = 90, // 双倍下注
            ReignOfBeasts = 100; // 兽王之治
    }
}

// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class GunbreakerSolidBarrel : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.GunbreakerSolidBarrelCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == GNB.SolidBarrel)
        {
            if (comboTime > 0)
            {
                if (lastComboMove == GNB.BrutalShell && level >= GNB.Levels.SolidBarrel)
                {
                    return GNB.SolidBarrel;
                }

                if (lastComboMove == GNB.KeenEdge && level >= GNB.Levels.BrutalShell)
                    return GNB.BrutalShell;
            }

            return GNB.KeenEdge;
        }

        return actionID;
    }
}

internal class GunbreakerGnashingFang : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.GunbreakerGnashingFangCont;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == GNB.GnashingFang)
        {
            if (level >= GNB.Levels.Continuation)
            {
                if (HasEffect(GNB.Buffs.ReadyToGouge))
                    return GNB.EyeGouge;

                if (HasEffect(GNB.Buffs.ReadyToTear))
                    return GNB.AbdomenTear;

                if (HasEffect(GNB.Buffs.ReadyToRip))
                    return GNB.JugularRip;
            }

            // Gnashing Fang > Savage Claw > Wicked Talon
            return OriginalHook(GNB.GnashingFang);
        }

        return actionID;
    }
}

internal class GunbreakerBurstStrikeFatedCircle : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.GnbAny;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == GNB.BurstStrike)
        {
            if (IsEnabled(CustomComboPreset.GunbreakerBurstStrikeCont))
            {
                if (level >= GNB.Levels.EnhancedContinuation && HasEffect(GNB.Buffs.ReadyToBlast) && CanUseAction(OriginalHook(GNB.Hypervelocity)))
                    return GNB.Hypervelocity;
            }
        }

        if (actionID == GNB.FatedCircle)
        {
            if (IsEnabled(CustomComboPreset.GunbreakerFatedCircleCont))
            {
                if (level >= GNB.Levels.EnhancedContinuation && HasEffect(GNB.Buffs.ReadyToFated))
                    return GNB.FatedBrand;
            }
        }

        return actionID;
    }
}


internal class GunbreakerDemonSlaughter : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.GunbreakerDemonSlaughterCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == GNB.DemonSlaughter)
        {

            if (comboTime > 0 && lastComboMove == GNB.DemonSlice && level >= GNB.Levels.DemonSlaughter)
            {
                return GNB.DemonSlaughter;
            }

            return GNB.DemonSlice;
        }

        return actionID;
    }
}
