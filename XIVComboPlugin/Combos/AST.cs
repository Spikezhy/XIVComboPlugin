using System.Linq;
using Dalamud.Game.ClientState.JobGauge.Enums;
using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】AST（占星术士）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class AST
{
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 33;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        Draw = 3590, // 抽取
        Redraw = 3593, // 重抽
        Combust = 3599, // 燃烧
        Benefic = 3594, // 愈疗
        Malefic = 3596, // 暗
        Malefic2 = 3598, // 暗二型
        Helios = 3600, // 天球
        AspectedHelios = 3601, // 状态天球
        Ascend = 3603, // 升天
        Lightspeed = 3606, // 光速
        Benefic2 = 3610, // 愈疗二式
        Synastry = 3612, // 共情
        CollectiveUnconscious = 3613, // 集体无意识
        Gravity = 3615, // 重力
        Balance = 4401, // 天平
        Bole = 4404, // 树木
        Arrow = 4402, // 箭
        Spear = 4403, // 枪
        Ewer = 4405, // 水瓶
        Spire = 4406, // 塔
        EarthlyStar = 7439, // 大地之星
        Malefic3 = 7442, // 暗三型
        MinorArcana = 7443, // 小阿尔卡那
        LordOfCrowns = 7444, // 王冠之主
        LadyofCrowns = 7445, // 王冠之后
        SleeveDraw = 7448, // 袖珍抽卡
        Divination = 16552, // 占卜
        CelestialOpposition = 16553, // 天体逆行
        Malefic4 = 16555, // 暗四型
        Horoscope = 16557, // 星盘
        NeutralSect = 16559, // 中庸学派
        Play = 17055, // 演奏
        CrownPlay = 25869, // 王冠演奏
        Astrodyne = 25870, // 星盘
        FallMalefic = 25871, // 坠暗
        Gravity2 = 25872, // 重力二型
        Exaltation = 25873, // 崇敬
        Macrocosmos = 25874, // 大宇宙
        UmbralDraw = 37018, // 冥极抽取
        AstralDraw = 37017, // 星极抽取
        Play1 = 37019, // 演奏一式
        Play2 = 37020, // 演奏二式
        Play3 = 37021, // 演奏三式
        MinorArcanaDT = 37022, // 小阿尔卡那·DT
        CombinedHelios = 37030, // 合并天球
        Oracle = 37029; // 神谕

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            Divining = 3893; // 预知
    }

    /// <summary>目标 Debuff 状态 ID：判断目标身上是否有流血/易伤等</summary>
    public static class Debuffs
    {
        public const ushort
            Combust = 838, // 燃烧
            Combust2 = 843, // 燃烧二型
            Combust3 = 1881; // 燃烧三型
    }

    /// <summary>解锁等级表：等级不够时不升级替换，避免低级号拿到高级技能</summary>
    public static class Levels
    {
        public const byte
            Ascend = 12, // 升天
            Benefic2 = 26, // 愈疗二式
            AstralDraw = 30, // 星极抽取
            Redraw = 40, // 重抽
            Astrodyne = 50, // 星盘
            MinorArcana = 70, // 小阿尔卡那
            CrownPlay = 70; // 王冠演奏
    }
}


// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class AstrologianPlay : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.AstrologianPlayDrawFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        var gauge = GetJobGauge<ASTGauge>();

        if (OriginalHook(actionID) == AST.Play1 && IsOriginal(AST.Play1))
            return gauge.ActiveDraw == DrawType.Astral ? OriginalHook(AST.AstralDraw) : OriginalHook(AST.UmbralDraw);

        if (OriginalHook(actionID) == AST.Play2 && IsOriginal(AST.Play2))
            return gauge.ActiveDraw == DrawType.Astral ? OriginalHook(AST.AstralDraw) : OriginalHook(AST.UmbralDraw);

        if (OriginalHook(actionID) == AST.Play3 && IsOriginal(AST.Play3))
            return gauge.ActiveDraw == DrawType.Astral ? OriginalHook(AST.AstralDraw) : OriginalHook(AST.UmbralDraw);

        if (OriginalHook(actionID) == AST.MinorArcanaDT && IsOriginal(AST.MinorArcanaDT))
            return gauge.ActiveDraw == DrawType.Astral ? OriginalHook(AST.AstralDraw) : OriginalHook(AST.UmbralDraw);

        return actionID;
    }
}

