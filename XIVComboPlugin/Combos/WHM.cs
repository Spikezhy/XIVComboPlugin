using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】WHM（白魔法师）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class WHM
{
    /// <summary>基础职业课 ID（如格斗家之于武僧）</summary>
    public const byte ClassID = 6;
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 24;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        Stone = 119, // 石肤
        Stone2 = 127, // 石肤二型
        Stone3 = 3568, // 石肤三型
        Glare = 16533, // 闪击
        Glare3 = 25859, // 闪击三型
        Glare4 = 37009, // 闪击四型
        Aero = 121, // 风属性
        Cure = 120, // 治疗
        Medica = 124, // 愈疗
        Raise = 125, // 复活
        Medica2 = 133, // 愈疗二式
        Cure2 = 135, // 治疗二式
        PresenceOfMind = 136, // 心眼
        Holy = 139, // 神圣
        Benediction = 140, // 神祝
        Asylum = 3569, // 庇护所
        Tetragrammaton = 3570, // 四字神言
        Assize = 3571, // 愈疗天平
        PlenaryIndulgence = 7433, // 宽恕
        AfflatusSolace = 16531, // 安慰
        AfflatusRapture = 16534, // 救疗
        AfflatusMisery = 16535, // 苦难
        Temperance = 16536, // 神祝
        Holy3 = 25860, // 神圣三型
        Aquaveil = 25861, // 水幕
        LiturgyOfTheBell = 25862, // 圣铃之仪
        Medica3 = 37010; // 愈疗三式

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort

            Glare4Ready = 3879; // 闪击四型就绪
    }

    /// <summary>目标 Debuff 状态 ID：判断目标身上是否有流血/易伤等</summary>
    public static class Debuffs
    {
        public const ushort
            Aero = 143, // 风属性
            Aero2 = 144, // 风属性二型
            Dia = 1871; // 天罚
    }

    /// <summary>解锁等级表：等级不够时不升级替换，避免低级号拿到高级技能</summary>
    public static class Levels
    {
        public const byte
            Raise = 12, // 复活
            Cure2 = 30, // 治疗二式
            AfflatusSolace = 52, // 安慰
            AfflatusMisery = 74, // 苦难
            AfflatusRapture = 76, // 救疗
            Glare4 = 92; // 闪击四型
    }
}

// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class WhiteMageAfflatusSolace : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.WhiteMageSolaceMiseryFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == WHM.AfflatusSolace)
        {
            var gauge = GetJobGauge<WHMGauge>();

            if (level >= WHM.Levels.AfflatusMisery && gauge.BloodLily == 3)
            {
                if (TargetIsEnemy())
                    return WHM.AfflatusMisery;
            }
        }

        return actionID;
    }
}

internal class WhiteMageAfflatusRapture : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.WhiteMageRaptureMiseryFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == WHM.AfflatusRapture)
        {
            var gauge = GetJobGauge<WHMGauge>();

            if (level >= WHM.Levels.AfflatusMisery && gauge.BloodLily == 3 && TargetIsEnemy())
                return WHM.AfflatusMisery;
        }

        return actionID;
    }
}
