using System;
using System.Linq;

using Dalamud.Game.ClientState.JobGauge.Enums;
using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】MNK（武僧）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class MNK
{
    /// <summary>基础职业课 ID（如格斗家之于武僧）</summary>
    public const byte ClassID = 2;
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 20;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        Bootshine = 53, // 连击
        TrueStrike = 54, // 正拳
        SnapPunch = 56, // 崩拳
        TwinSnakes = 61, // 双掌打
        ArmOfTheDestroyer = 62, // 破砕神拳
        Demolish = 66, // 破碎拳
        PerfectBalance = 69, // 完美平衡
        Rockbreaker = 70, // 地烈脚
        DragonKick = 74, // 龙眼
        Meditation = 3546, // 冥想
        FormShift = 4262, // 变换体势
        RiddleOfFire = 7395, // 火之罗达
        Brotherhood = 7396, // 兄弟
        FourPointFury = 16473, // 四面拳
        Enlightenment = 16474, // 启蒙
        SteeledPeak = 25761, // 钢峰
        HowlingFist = 25763, // 咆哮拳
        MasterfulBlitz = 25764, // 妙技连击
        RiddleOfWind = 25766, // 风之罗达
        ShadowOfTheDestroyer = 25767, // 破砕影
        SteeledMeditation = 36942, // 钢冥想
        EnlightenedMeditation = 36943, // 启冥想
        LeapingOpo = 36945, // 跃猿
        RisingRaptor = 36946, // 升猛兽
        PouncingCoeurl = 36947; // 扑豹

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            OpoOpoForm = 107, // 猿猴形
            RaptorForm = 108, // 猛禽形
            CoerlForm = 109, // 猎豹形
            PerfectBalance = 110, // 完美平衡
            Brotherhood = 1185, // 兄弟
            LeadenFist = 1861, // 重拳
            FormlessFist = 2513, // 无形拳
            DisciplinedFist = 3001; // 修罗拳
    }

    /// <summary>目标 Debuff 状态 ID：判断目标身上是否有流血/易伤等</summary>
    public static class Debuffs
    {
        public const ushort
            Demolish = 246; // 破碎拳
    }

    /// <summary>解锁等级表：等级不够时不升级替换，避免低级号拿到高级技能</summary>
    public static class Levels
    {
        public const byte
            Bootshine = 1, // 连击
            TrueStrike = 4, // 正拳
            SnapPunch = 6, // 崩拳
            Meditation = 15, // 冥想
            SteeledMeditation = 15, // 钢冥想
            TwinSnakes = 18, // 双掌打
            ArmOfTheDestroyer = 26, // 破砕神拳
            Rockbreaker = 30, // 地烈脚
            Demolish = 30, // 破碎拳
            FourPointFury = 45, // 四面拳
            HowlingFist = 40, // 咆哮拳
            DragonKick = 50, // 龙眼
            PerfectBalance = 50, // 完美平衡
            FormShift = 52, // 变换体势
            EnhancedPerfectBalance = 60, // 强化完美平衡
            MasterfulBlitz = 60, // 妙技连击
            RiddleOfFire = 68, // 火之罗达
            Brotherhood = 70, // 兄弟
            Enlightenment = 70, // 启蒙
            RiddleOfWind = 72, // 风之罗达
            EnlightenedMeditation = 74, // 启冥想
            ShadowOfTheDestroyer = 82; // 破砕影
    }
}

// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class MonkOpoCombo : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.MonkOpoFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == MNK.Bootshine || actionID == MNK.LeapingOpo)
        {
            var gauge = GetJobGauge<MNKGauge>();

            if (gauge.OpoOpoFury == 0 && level >= MNK.Levels.DragonKick)
                return MNK.DragonKick;
        }

        return actionID;
    }
}

internal class MonkRaptorCombo : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.MonkRaptorFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == MNK.TrueStrike || actionID == MNK.RisingRaptor)
        {
            var gauge = GetJobGauge<MNKGauge>();

            if (gauge.RaptorFury == 0 && level >= MNK.Levels.TwinSnakes)
                return MNK.TwinSnakes;
        }

        return actionID;
    }
}

internal class MonkCoeurlCombo : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.MonkCoeurlFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == MNK.SnapPunch || actionID == MNK.PouncingCoeurl)
        {
            var gauge = GetJobGauge<MNKGauge>();

            if (gauge.CoeurlFury == 0 && level >= MNK.Levels.Demolish)
                return MNK.Demolish;
        }

        return actionID;
    }
}

internal class MonkPerfectBalance : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.MonkPerfectBalanceFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == MNK.PerfectBalance)
        {
            var gauge = GetJobGauge<MNKGauge>();

            if (!gauge.BeastChakra.Contains(BeastChakra.None) && level >= MNK.Levels.MasterfulBlitz)
                // Chakra actions
                return OriginalHook(MNK.MasterfulBlitz);
        }

        return actionID;
    }
}
