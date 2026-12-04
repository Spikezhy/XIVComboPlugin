using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】SCH（学者）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class SCH
{
    /// <summary>基础职业课 ID（如格斗家之于武僧）</summary>
    public const byte ClassID = 15;
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 28;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        Aetherflow = 166, // 以太泉
        EnergyDrain = 167, // 能量汲取
        Resurrection = 173, // 复活
        Ruin = 17869, // 毁坏
        Broil = 3584, // 灼热
        Broil2 = 7435, // 灼热二型
        Broil3 = 16541, // 灼热三型
        Broil4 = 25865, // 灼热四型
        Bio = 17864, // 毒菌
        Adloquium = 185, // 士气鼓舞
        SacredSoil = 188, // 神圣土壤
        Lustrate = 189, // 生命挑拨
        Physick = 190, // 医术
        Indomitability = 3583, // 不屈
        DeploymentTactics = 3585, // 展开战术
        EmergencyTactics = 3586, // 紧急战术
        Dissipation = 3587, // 消散
        Excogitation = 7434, // 深谋远虑
        ChainStratagem = 7436, // 连策
        Aetherpact = 7437, // 以太契约
        WhisperingDawn = 16537, // 晨曦低语
        FeyIllumination = 16538, // 精灵明光
        Recitation = 16542, // 再咏唱
        FeyBless = 16543, // 精灵祝福
        SummonSeraph = 16545, // 召唤炽天使
        Consolation = 16546, // 慰藉
        SummonEos = 17215, // 召唤伊俄斯
        SummonSelene = 17216, // 召唤塞勒涅
        Ruin2 = 17870, // 毁坏二型
        Seraphism = 37014; // 炽天使

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            Dissipation = 791, // 消散
            Recitation = 1896, // 再咏唱
            Seraphism = 3884, // 炽天使
            SeraphismAura = 3885; // 炽天使光环
    }

    /// <summary>目标 Debuff 状态 ID：判断目标身上是否有流血/易伤等</summary>
    public static class Debuffs
    {
        public const ushort
            Bio = 179, // 毒菌
            Bio2 = 189, // 毒菌二型
            Biolysis = 1895; // 生物崩坏
    }

    /// <summary>解锁等级表：等级不够时不升级替换，避免低级号拿到高级技能</summary>
    public static class Levels
    {
        public const byte
            Resurrection = 12, // 复活
            Adloquium = 30, // 士气鼓舞
            Aetherflow = 45, // 以太泉
            Lustrate = 45, // 生命挑拨
            Excogitation = 62, // 深谋远虑
            ChainStratagem = 66, // 连策
            Recitation = 74, // 再咏唱
            Consolation = 80, // 慰藉
            SummonSeraph = 80; // 召唤炽天使
    }
}


// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class ScholarEnergyDrain : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.ScholarEnergyDrainAetherflowFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == SCH.EnergyDrain)
        {
            var gauge = GetJobGauge<SCHGauge>();

            if (level >= SCH.Levels.Aetherflow && gauge.Aetherflow == 0)
                return SCH.Aetherflow;
        }

        return actionID;
    }
}