using System;

using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】WAR（战士）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class WAR
{
    /// <summary>基础职业课 ID（如格斗家之于武僧）</summary>
    public const byte ClassID = 3;
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 21;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        HeavySwing = 31, // 重斧
        Maim = 37, // 凶残
        Berserk = 38, // 狂暴
        ThrillOfBattle = 40, // 战栗
        Overpower = 41, // 超压斧
        StormsPath = 42, // 暴风路径
        StormsEye = 45, // 暴风眼
        Defiance = 48, // 挑衅姿态
        InnerBeast = 49, // 原始兽性
        SteelCyclone = 51, // 钢铁旋风
        Infuriate = 52, // 激怒
        FellCleave = 3549, // 凶残扫击
        Decimate = 3550, // 灭却
        RawIntuition = 3551, // 直觉
        Equilibrium = 3552, // 均衡
        InnerRelease = 7389, // 释放
        MythrilTempest = 16462, // 铁战车
        ChaoticCyclone = 16463, // 混沌旋风
        NascentFlash = 16464, // 原初之闪
        InnerChaos = 16465, // 内在混沌
        Bloodwhetting = 25751, // 血气
        PrimalRend = 25753, // 原初之魂
        DefianceRemoval = 32066, // 挑衅姿态解除
        PrimalWrath = 36924, // 原初之怒
        PrimalRuination = 36925; // 原初之毁

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            Berserk = 86, // 狂暴
            Defiance = 91, // 挑衅姿态
            InnerRelease = 1177, // 释放
            NascentChaos = 1897, // 原初混沌
            PrimalRendReady = 2624, // 原初之魂就绪
            SurgingTempest = 2677, // 涌动暴风
            Wrathful = 3901, // 愤怒
            PrimalRuinationReady = 3834; // 原初之毁就绪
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
            Maim = 4, // 凶残
            Berserk = 6, // 狂暴
            Defiance = 10, // 挑衅姿态
            StormsPath = 26, // 暴风路径
            ThrillOfBattle = 30, // 战栗
            InnerBeast = 35, // 原始兽性
            MythrilTempest = 40, // 铁战车
            StormsEye = 50, // 暴风眼
            Infuriate = 50, // 激怒
            FellCleave = 54, // 凶残扫击
            RawIntuition = 56, // 直觉
            Equilibrium = 58, // 均衡
            Decimate = 60, // 灭却
            InnerRelease = 70, // 释放
            MythrilTempestTrait = 74, // 铁战车特性
            NascentFlash = 76, // 原初之闪
            InnerChaos = 80, // 内在混沌
            Bloodwhetting = 82, // 血气
            PrimalRend = 90, // 原初之魂
            PrimalWrath = 96, // 原初之怒
            PrimalRuination = 100; // 原初之毁
    }
}

// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class WarriorStormsPathCombo : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.WarriorStormsPathCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == WAR.StormsPath)
        {
            if (lastComboMove == WAR.Maim && level >= WAR.Levels.StormsPath)
            {
                return WAR.StormsPath;
            }

            // Heavy Swing AND Maim are shared with the other Storm's combo — tint both steps.
            if (lastComboMove == WAR.HeavySwing && level >= WAR.Levels.Maim)
            {
                return (WAR.Maim, this.Tint);
            }

            return (WAR.HeavySwing, this.Tint);
        }

        return actionID;
    }
}

internal class WarriorStormsEyeCombo : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.WarriorStormsEyeCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
	{

		if (actionID == WAR.StormsEye)
		{
			if (lastComboMove == WAR.Maim && level >= WAR.Levels.StormsEye)
			{
				return WAR.StormsEye;
			}

			// Heavy Swing AND Maim are shared with the other Storm's combo — tint both steps.
			if (lastComboMove == WAR.HeavySwing && level >= WAR.Levels.Maim)
                {
                    return (WAR.Maim, this.Tint);
                }

                return (WAR.HeavySwing, this.Tint);
        }

        return actionID;
    }
}

internal class WarriorMythrilTempestCombo : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.WarriorMythrilTempestCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == WAR.MythrilTempest)
        {
            if (lastComboMove == WAR.Overpower && level >= WAR.Levels.MythrilTempest)
            {
                return WAR.MythrilTempest;
            }

            return WAR.Overpower;
        }

        return actionID;
    }
}
