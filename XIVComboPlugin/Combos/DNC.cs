using System;
using System.Linq;

using Dalamud.Game.ClientState.JobGauge.Types;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.UI;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】DNC（舞者）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class DNC
{
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 38;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        // Single Target
        Cascade = 15989, // 瀑布
        Fountain = 15990, // 喷泉
        ReverseCascade = 15991, // 逆瀑布
        Fountainfall = 15992, // 泉落
        // AoE
        Windmill = 15993, // 风车
        Bladeshower = 15994, // 刃雨
        RisingWindmill = 15995, // 升风车
        Bloodshower = 15996, // 血雨
        // Dancing
        StandardStep = 15997, // 标准舞步
        StandardFinish = 16003, // 标准收尾
        TechnicalStep = 15998, // 技巧舞步
        TechnicalFinish = 16004, // 技巧收尾
        Tillana = 25790, // 蒂拉娜
        LastDance = 36983, // 终舞
        FinishingMove = 36984, // 终结一击
        // Fans
        FanDance1 = 16007, // 扇舞一式
        FanDance2 = 16008, // 扇舞二式
        FanDance3 = 16009, // 扇舞三式
        FanDance4 = 25791, // 扇舞四式
        // Steps
        Emboite = 15999, // 库佩
        Entrechat = 16000, // 昂特雷夏
        Jete = 16001, // 吉泰
        Pirouette = 16002, // 皮鲁埃特

        // Other
        SaberDance = 16005, // 军刀舞
        ClosedPosition = 16006, // 闭合姿势
        EnAvant = 16010, // 向前
        Devilment = 16011, // 恶魔之舞
        Flourish = 16013, // 百花
        Improvisation = 16014, // 即兴
        StarfallDance = 25792, // 星落舞
        DanceOfTheDawn = 36985; // 晨曦之舞

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            ClosedPosition = 1823, // 闭合姿势
            FlourishingSymmetry = 3017, // 百花对称
            FlourishingFlow = 3018, // 百花流动
            FlourishingFinish = 2698, // 百花收尾
            FlourishingStarfall = 2700, // 百花星落
            SilkenSymmetry = 2693, // 丝绢对称
            SilkenFlow = 2694, // 丝绢流动
            StandardStep = 1818, // 标准舞步
            StandardFinish = 1821, // 标准收尾
            TechnicalStep = 1819, // 技巧舞步
            TechnicalFinish = 1822, // 技巧收尾
            ThreefoldFanDance = 1820, // 三重扇舞
            FourfoldFanDance = 2699, // 四重扇舞
            LastDanceReady = 3867, // 终舞就绪
            FinishingMoveReady = 3868, // 终结一击就绪
            DanceOfTheDawnReady = 3869; // 晨曦之舞就绪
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
            Cascade = 1, // 瀑布
            Fountain = 2, // 喷泉
            Windmill = 15, // 风车
            StandardStep = 15, // 标准舞步
            ReverseCascade = 20, // 逆瀑布
            Bladeshower = 25, // 刃雨
            RisingWindmill = 35, // 升风车
            Fountainfall = 40, // 泉落
            Bloodshower = 45, // 血雨
            ClosedPosition = 60, // 闭合姿势
            FanDance3 = 66, // 扇舞三式
            TechnicalStep = 70, // 技巧舞步
            Flourish = 72, // 百花
            SaberDance = 76, // 军刀舞
            Tillana = 82, // 蒂拉娜
            FanDance4 = 86, // 扇舞四式
            StarfallDance = 90, // 星落舞
            LastDance = 92, // 终舞
            FinishingMove = 96, // 终结一击
            DanceOfTheDawn = 100; // 晨曦之舞
    }
}


// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class DancerFanDance12 : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.DncAny;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == DNC.FanDance1 || actionID == DNC.FanDance2)
        {
            if (level < DNC.Levels.FanDance3)
                return actionID;

            if (IsEnabled(CustomComboPreset.DancerFanDance3Feature) && HasEffect(DNC.Buffs.ThreefoldFanDance))
                    return DNC.FanDance3;
        }

        return actionID;
    }
}


internal class DancerFlourish : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.DncAny;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == DNC.Flourish)
        {
            if (IsEnabled(CustomComboPreset.DancerFlourishFan4Feature))
            {
                if (level >= DNC.Levels.FanDance4 && HasEffect(DNC.Buffs.FourfoldFanDance))
                    return DNC.FanDance4;
            }
        }

        return actionID;
    }
}

internal class DancerWindmillBladeshower : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.DancerAoeProcs;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == DNC.Windmill || actionID == DNC.Bladeshower ||
            actionID == DNC.RisingWindmill || actionID == DNC.Bloodshower)
        {
            if (actionID == DNC.Windmill && level >= DNC.Levels.RisingWindmill &&
                (HasEffect(DNC.Buffs.FlourishingSymmetry) || HasEffect(DNC.Buffs.SilkenSymmetry)))
                return DNC.RisingWindmill;

            if (actionID == DNC.Bladeshower && level >= DNC.Levels.Bloodshower &&
                (HasEffect(DNC.Buffs.FlourishingFlow) || HasEffect(DNC.Buffs.SilkenFlow)))
                return DNC.Bloodshower;
        }

        return actionID;
    }
}

internal class DancerCascadeFountain : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.DancerStProcs;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == DNC.Cascade && level >= DNC.Levels.ReverseCascade &&
            (HasEffect(DNC.Buffs.FlourishingSymmetry) || HasEffect(DNC.Buffs.SilkenSymmetry)))
            return DNC.ReverseCascade;

        if (actionID == DNC.Fountain && level >= DNC.Levels.Fountainfall &&
            (HasEffect(DNC.Buffs.FlourishingFlow) || HasEffect(DNC.Buffs.SilkenFlow)))
            return DNC.Fountainfall;

        return actionID;
    }
}

internal class DancerAutoStep : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.DancerAutoStepFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID != DNC.Emboite && actionID != DNC.Entrechat &&
            actionID != DNC.Jete && actionID != DNC.Pirouette)
            return actionID;

        var gauge = GetJobGauge<DNCGauge>();

        if (!gauge.IsDancing)
            return actionID;

        var next = gauge.NextStep;

        // NextStep decodes past the end of the sequence into a non-step id; only
        // replace with an actual step action.
        if (next < DNC.Emboite || next > DNC.Pirouette)
            return actionID;

        return next;
    }
}