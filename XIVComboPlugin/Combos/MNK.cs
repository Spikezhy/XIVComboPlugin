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
// 【连招逻辑区】武僧仅保留单键连招（v3 流程）
// 最高优先：三格脉轮满 → MasterfulBlitz（OriginalHook 自动变苍气炮/爆裂脚/翻天脚/斗魂旋风脚）
// 完美平衡中未满：不看功力，按盘状态定目标组合攒三格脉轮
//   缺阴盘 → 凑三格相同（苍气炮→阴盘）
//   缺阳盘 → 凑三格不同（爆裂脚→阳盘）
//   双盘满 → 随意凑（完全体斗魂旋风脚）
// 无 PB：读身形 + 功力走正常循环（不产脉轮）
// ============================================================================
internal class MonkSingleKeyCombo : CustomCombo
{
    // 热键入口：三个 builder + 三个 finisher 及其 DT 升级版
    private static bool IsEntryAction(uint actionID)
        => actionID is MNK.Bootshine or MNK.LeapingOpo or MNK.DragonKick
            or MNK.TrueStrike or MNK.RisingRaptor or MNK.TwinSnakes
            or MNK.SnapPunch or MNK.PouncingCoeurl or MNK.Demolish;

    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.MonkSingleKeyCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (!IsEntryAction(actionID))
            return actionID;

        var gauge = GetJobGauge<MNKGauge>();

        // —— 最高优先：三格脉轮满 → 释放 MasterfulBlitz ——
        // 苍气炮/爆裂脚/翻天脚/斗魂旋风脚由 OriginalHook 按量谱+盘状态自动变身
        // 不依赖 PB Buff；未满则原样走下方原有逻辑
        if (level >= MNK.Levels.MasterfulBlitz && !gauge.BeastChakra.Contains(BeastChakra.None))
            return OriginalHook(MNK.MasterfulBlitz);

        // —— 完美平衡分支（需已解锁妙技连击）——
        if (level >= MNK.Levels.MasterfulBlitz && HasEffect(MNK.Buffs.PerfectBalance))
        {
            // 三格满 → Blitz（与上方最高优先重复，保留结构不影响原逻辑）
            if (!gauge.BeastChakra.Contains(BeastChakra.None))
                return OriginalHook(MNK.MasterfulBlitz);

            // 未满 → 按盘状态定目标，直接打目标脉轮对应线（不看功力）
            return GetChakraFillSkill(gauge);
        }

        // —— 正常身形循环（不产脉轮）——
        return GetFormLoopSkill(gauge, level);
    }

    /// <summary>PB 攒脉轮：按 阴/阳盘 缺失情况决定凑相同还是不同，返回对应线的 finisher。</summary>
    private static uint GetChakraFillSkill(MNKGauge gauge)
    {
        var chakras = gauge.BeastChakra;
        var nadi = gauge.Nadi;
        var hasLunar = nadi.HasFlag(Nadi.Lunar);
        var hasSolar = nadi.HasFlag(Nadi.Solar);

        BeastChakra targetType;

        if (!hasLunar)
        {
            // 缺阴盘 → 凑三格相同：沿用已有类型，空则默认猿猴
            var existing = chakras.FirstOrDefault(c => c != BeastChakra.None);
            targetType = existing != BeastChakra.None ? existing : BeastChakra.OpoOpo;
        }
        else if (!hasSolar)
        {
            // 缺阳盘 → 凑三格不同：补尚未拥有的类型
            targetType = FirstMissing(chakras);
        }
        else
        {
            // 双盘已满 → 随意补满（下一次 Blitz 即完全体）
            targetType = FirstMissing(chakras);
        }

        // 目标线 finisher（PB 下无身形限制，OriginalHook 取 DT 升级版）
        return targetType switch
        {
            BeastChakra.Raptor => OriginalHook(MNK.TrueStrike),
            BeastChakra.Coeurl => OriginalHook(MNK.SnapPunch),
            _ => OriginalHook(MNK.Bootshine),
        };
    }

    private static BeastChakra FirstMissing(BeastChakra[] chakras)
    {
        foreach (var t in new[] { BeastChakra.OpoOpo, BeastChakra.Raptor, BeastChakra.Coeurl })
        {
            if (!chakras.Contains(t))
                return t;
        }

        return BeastChakra.OpoOpo;
    }

    /// <summary>正常循环：按当前身形选线，线内按功力选 builder/finisher。无身形默认猿猴线。</summary>
    private static uint GetFormLoopSkill(MNKGauge gauge, byte level)
    {
        // 猿猴形 或 无身形（起手/刚出 PB）
        if (HasEffect(MNK.Buffs.OpoOpoForm) ||
            (!HasEffect(MNK.Buffs.RaptorForm) && !HasEffect(MNK.Buffs.CoerlForm)))
        {
            if (gauge.OpoOpoFury == 0 && level >= MNK.Levels.DragonKick)
                return MNK.DragonKick;

            return OriginalHook(MNK.Bootshine);
        }

        if (HasEffect(MNK.Buffs.RaptorForm))
        {
            if (gauge.RaptorFury == 0 && level >= MNK.Levels.TwinSnakes)
                return MNK.TwinSnakes;

            return OriginalHook(MNK.TrueStrike);
        }

        // 猎豹形
        if (gauge.CoeurlFury == 0 && level >= MNK.Levels.Demolish)
            return MNK.Demolish;

        return OriginalHook(MNK.SnapPunch);
    }
}

// ============================================================================
// AOE 单键连招：与单体同构（Blitz 最高优先 / PB 攒盘），差异仅在：
// 正常循环只读身形、每身形固定一个 AOE 技能（无功力二选一）
// PB 攒脉轮打目标线 AOE（破砕 / 四面拳 / 地烈脚）
// ============================================================================
internal class MonkAoeSingleKeyCombo : CustomCombo
{
    // 热键入口：仅三个 AOE 技能及其 DT 升级版
    private static bool IsEntryAction(uint actionID)
        => actionID is MNK.ArmOfTheDestroyer or MNK.ShadowOfTheDestroyer
            or MNK.FourPointFury or MNK.Rockbreaker;

    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.MonkAoeSingleKeyCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (!IsEntryAction(actionID))
            return actionID;

        var gauge = GetJobGauge<MNKGauge>();

        // —— 最高优先：三格脉轮满 → MasterfulBlitz（同单体）——
        if (level >= MNK.Levels.MasterfulBlitz && !gauge.BeastChakra.Contains(BeastChakra.None))
            return OriginalHook(MNK.MasterfulBlitz);

        // —— 完美平衡中未满 → 打目标线 AOE 攒脉轮（不看功力）——
        if (level >= MNK.Levels.MasterfulBlitz && HasEffect(MNK.Buffs.PerfectBalance))
            return GetAoeChakraFillSkill(gauge);

        // —— 正常 AOE 循环：只读身形，每身形一个技能 ——
        return GetAoeFormLoopSkill();
    }

    /// <summary>PB 攒脉轮：盘状态定目标组合，打对应线 AOE。</summary>
    private static uint GetAoeChakraFillSkill(MNKGauge gauge)
    {
        var chakras = gauge.BeastChakra;
        var nadi = gauge.Nadi;
        var hasLunar = nadi.HasFlag(Nadi.Lunar);
        var hasSolar = nadi.HasFlag(Nadi.Solar);

        BeastChakra targetType;

        if (!hasLunar)
        {
            // 缺阴盘 → 凑三格相同
            var existing = chakras.FirstOrDefault(c => c != BeastChakra.None);
            targetType = existing != BeastChakra.None ? existing : BeastChakra.OpoOpo;
        }
        else
        {
            // 缺阳盘 → 凑不同；双盘满 → 随意补满
            targetType = FirstMissing(chakras);
        }

        return targetType switch
        {
            BeastChakra.Raptor => MNK.FourPointFury,
            BeastChakra.Coeurl => MNK.Rockbreaker,
            _ => OriginalHook(MNK.ArmOfTheDestroyer),
        };
    }

    private static BeastChakra FirstMissing(BeastChakra[] chakras)
    {
        foreach (var t in new[] { BeastChakra.OpoOpo, BeastChakra.Raptor, BeastChakra.Coeurl })
        {
            if (!chakras.Contains(t))
                return t;
        }

        return BeastChakra.OpoOpo;
    }

    /// <summary>正常 AOE 循环：只读身形，每身形固定一个技能（OriginalHook 取升级版）。</summary>
    private static uint GetAoeFormLoopSkill()
    {
        if (HasEffect(MNK.Buffs.OpoOpoForm) ||
            (!HasEffect(MNK.Buffs.RaptorForm) && !HasEffect(MNK.Buffs.CoerlForm)))
            return OriginalHook(MNK.ArmOfTheDestroyer);

        if (HasEffect(MNK.Buffs.RaptorForm))
            return MNK.FourPointFury;

        return MNK.Rockbreaker;
    }
}
