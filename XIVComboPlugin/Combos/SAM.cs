using System.Linq;
using Dalamud.Game.ClientState.JobGauge.Enums;
using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】SAM（武士）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class SAM
{
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 34;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        // Single target
        Hakaze = 7477, // 斩铁
        Jinpu = 7478, // 阵风
        Shifu = 7479, // 疾风
        Yukikaze = 7480, // 雪月花
        Gekko = 7481, // 月光
        Kasha = 7482, // 花车
        Gyofu = 36963, // 狂风
        // AoE
        Fuga = 7483, // 风
        Mangetsu = 7484, // 满月
        Oka = 7485, // 樱花
        Fuko = 25780, // 狂风
        // Iaijutsu and Tsubame
        Iaijutsu = 7867, // 居合
        MidareSetsugekka = 7487, // 乱雪月花
        TenkaGoken = 7488, // 天下五剑
        Higanbana = 7489, // 彼岸花
        TsubameGaeshi = 16483, // 燕返
        KaeshiGoken = 16485, // 燕返五剑
        KaeshiSetsugekka = 16486, // 燕返雪月花
        TendoGoken = 36965, // 天道五剑
        TendoSetsugekka = 36966, // 天道雪月花
        TendoKaeshiGoken = 36967, // 天道燕返五剑
        TendoKaeshiSetsugekka = 36968, // 天道燕返雪月花
        // Misc
        HissatsuShinten = 7490, // 秘剑·心天
        HissatsuKyuten = 7491, // 秘剑·九天
        HissatsuSenei = 16481, // 秘剑·闪影
        HissatsuGuren = 7496, // 秘剑·红莲
        Ikishoten = 16482, // 意气冲天
        Shoha = 16487, // 照破
        OgiNamikiri = 25781, // 伪典·天岚
        KaeshiNamikiri = 25782, // 燕返·天岚
        Zanshin = 36964; // 残心

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            MeikyoShisui = 1233, // 明镜止水
            EyesOpen = 1252, // 睁眼
            Fugetsu = 1298, // 风月
            Fuka = 1299, // 风花
            OgiNamikiriReady = 2959, // 伪典·天岚就绪
            ZanshinReady = 3855; // 残心就绪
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
            Jinpu = 4, // 阵风
            Enpi = 15, // 燕飞
            Shifu = 18, // 疾风
            Fuga = 26, // 风
            Gekko = 30, // 月光
            Higanbana = 30, // 彼岸花
            Mangetsu = 35, // 满月
            Kasha = 40, // 花车
            TenkaGoken = 40, // 天下五剑
            Oka = 45, // 樱花
            Yukikaze = 50, // 雪月花
            MeikyoShisui = 50, // 明镜止水
            MidareSetsugekka = 50, // 乱雪月花
            HissatsuShinten = 52, // 秘剑·心天
            HissatsuGyoten = 54, // 秘剑·晓天
            HissatsuYaten = 56, // 秘剑·夜天
            HissatsuKyuten = 64, // 秘剑·九天
            Ikishoten = 68, // 意气冲天
            HissatsuGuren = 70, // 秘剑·红莲
            HissatsuSenei = 72, // 秘剑·闪影
            TsubameGaeshi = 74, // 燕返
            Shoha = 80, // 照破
            Hyosetsu = 86, // 冰雪
            Fuko = 86, // 狂风
            OgiNamikiri = 90, // 伪典·天岚
            Zanshin = 96, // 残心
            Tendo = 100; // 天道
    }
}

// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class SamuraiYukikaze : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.SamuraiYukikazeCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == SAM.Yukikaze)
            {
                if (level >= SAM.Levels.MeikyoShisui && HasEffect(SAM.Buffs.MeikyoShisui))
                    return SAM.Yukikaze;

                if ((lastComboMove == SAM.Hakaze || lastComboMove == SAM.Gyofu) && level >= SAM.Levels.Yukikaze)
                    return SAM.Yukikaze;

                return (OriginalHook(SAM.Hakaze), this.Tint);
        }

        return actionID;
    }
}

internal class SamuraiGekko : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.SamuraiGekkoCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == SAM.Gekko)
            {
                if (level >= SAM.Levels.MeikyoShisui && HasEffect(SAM.Buffs.MeikyoShisui))
                    return SAM.Gekko;

                if (lastComboMove == SAM.Jinpu && level >= SAM.Levels.Gekko)
                    return SAM.Gekko;

                if ((lastComboMove == SAM.Hakaze || lastComboMove == SAM.Gyofu) && level >= SAM.Levels.Jinpu)
                    return SAM.Jinpu;

                return (OriginalHook(SAM.Hakaze), this.Tint);
        }

        return actionID;
    }
}

internal class SamuraiKasha : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.SamuraiKashaCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == SAM.Kasha)
            {
                if (level >= SAM.Levels.MeikyoShisui && HasEffect(SAM.Buffs.MeikyoShisui))
                    return SAM.Kasha;

                if (lastComboMove == SAM.Shifu && level >= SAM.Levels.Kasha)
                    return SAM.Kasha;

                if ((lastComboMove == SAM.Hakaze || lastComboMove == SAM.Gyofu) && level >= SAM.Levels.Shifu)
                    return SAM.Shifu;

                return (OriginalHook(SAM.Hakaze), this.Tint);
        }

        return actionID;
    }
}


internal class SamuraiMangetsu : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.SamuraiMangetsuCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == SAM.Mangetsu)
        {
            if (level >= SAM.Levels.MeikyoShisui && HasEffect(SAM.Buffs.MeikyoShisui))
                return SAM.Mangetsu;
            if ((lastComboMove == SAM.Fuga || lastComboMove == SAM.Fuko) && level >= SAM.Levels.Mangetsu)
                return SAM.Mangetsu;

            return (OriginalHook(SAM.Fuga), this.Tint);
        }

        return actionID;
    }
}

internal class SamuraiOka : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.SamuraiOkaCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == SAM.Oka)
        {
            if (level >= SAM.Levels.MeikyoShisui && HasEffect(SAM.Buffs.MeikyoShisui))
                return SAM.Oka;
            if ((lastComboMove == SAM.Fuga || lastComboMove == SAM.Fuko) && level >= SAM.Levels.Oka)
                return SAM.Oka;

            return (OriginalHook(SAM.Fuga), this.Tint);
        }

        return actionID;
    }
}

internal class SamuraiIaijutsu : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.SamuraiIaijutsuTsubameGaeshiFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == SAM.Iaijutsu)
        {
            if (level >= SAM.Levels.TsubameGaeshi
                && CanUseAction(OriginalHook(SAM.TsubameGaeshi))
                && (OriginalHook(SAM.Iaijutsu) != SAM.Higanbana)
                )
                return OriginalHook(SAM.TsubameGaeshi);
        }

        return actionID;
    }
}
