using Dalamud.Game.ClientState.JobGauge.Types;
using System;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】SGE（贤者）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 本文件仅提供职业数据常量（无独立连招类），连招逻辑可能在其他文件或未启用。
// ============================================================================
internal static class SGE
{
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 40;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        Dosis = 24283, // 诊断
        Dosis2 = 24306, // 诊断二型
        Dosis3 = 24312, // 诊断三型
        Diagnosis = 24284, // 诊断术
        Kardia = 24285, // 卡尔迪亚
        Prognosis = 24286, // 愈疗
        Egeiro = 24287, // 苏生
        Physis = 24288, // 自然
        Phlegma = 24289, // 痰
        Eukrasia = 24290, // 偏析
        EukrasianDiagnosis = 24291, // 偏析诊断术
        EukrasianPrognosis = 24292, // 偏析愈疗
        Soteria = 24294, // 救世
        Druochole = 24296, // 德鲁霍尔
        Dyskrasia = 24297, // 冥想
        Kerachole = 24298, // 凯拉霍
        Ixochole = 24299, // 伊克斯霍尔
        Zoe = 24300, // 佐伊
        Pepsis = 24301, // 泻药
        Physis2 = 24302, // 自然二型
        Taurochole = 24303, // 陶洛霍
        Toxikon = 24304, // 毒击
        Haima = 24305, // 海玛
        Phlegma2 = 24307, // 痰二型
        Rhizomata = 24309, // 根毛
        Holos = 24310, // 全像
        Panhaima = 24311, // 泛海玛
        Phlegma3 = 24313, // 痰三型
        EukrasianDosis = 24314, // 偏析诊断
        Dyskrasia2 = 24315, // 冥想二型
        Krasis = 24317, // 克拉西斯
        Pneuma = 24318, // 灵气
        EukrasianDyskrasia = 37032, // 偏析冥想
        EukrasianPrognosis2 = 37034, // 偏析愈疗二型
        Psyche = 37033; // 精神

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            Kardion = 2604, // 卡尔迪恩
            Eukrasia = 2606; // 偏析
    }

    /// <summary>目标 Debuff 状态 ID：判断目标身上是否有流血/易伤等</summary>
    public static class Debuffs
    {
        public const ushort
            EukrasianDosis = 2614, // 偏析诊断
            EukrasianDosis2 = 2615, // 偏析诊断二型
            EukrasianDosis3 = 2616; // 偏析诊断三型
    }

    /// <summary>解锁等级表：等级不够时不升级替换，避免低级号拿到高级技能</summary>
    public static class Levels
    {
        public const ushort
            Dosis = 1, // 诊断
            Prognosis = 10, // 愈疗
            Egeiro = 12, // 苏生
            Phlegma = 26, // 痰
            Soteria = 35, // 救世
            Druochole = 45, // 德鲁霍尔
            Dyskrasia = 46, // 冥想
            Kerachole = 50, // 凯拉霍
            Ixochole = 52, // 伊克斯霍尔
            Physis2 = 60, // 自然二型
            Taurochole = 62, // 陶洛霍
            Toxicon = 66, // 毒击
            Haima = 70, // 海玛
            Phlegma2 = 72, // 痰二型
            Dosis2 = 72, // 诊断二型
            Rhizomata = 74, // 根毛
            Holos = 76, // 全像
            Panhaima = 80, // 泛海玛
            Phlegma3 = 82, // 痰三型
            Dosis3 = 82, // 诊断三型
            Dyskrasia2 = 82, // 冥想二型
            Toxikon2 = 82, // 毒击二型
            Krasis = 86, // 克拉西斯
            Pneuma = 90, // 灵气
            Psyche = 92, // 精神
            Philosophia = 100; // 哲学
    }
}
