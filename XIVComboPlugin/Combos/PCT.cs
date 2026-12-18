using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】PCT（绘灵法师）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class PCT
{
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 42;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        FireRedST = 34650, // 火红单体
        AeroGreenST = 34651, // 风绿单体
        WaterBlueST = 34652, // 水蓝单体
        BlizzardCyanST = 34653, // 冰青单体
        EarthYellowST = 34654, // 土黄单体
        ThunderMagentaST = 34655, // 暴雷品红单体

        FireRedAoE = 34656, // 火红范围
        AeroGreenAoE = 34657, // 风绿范围
        WaterBlueAoE = 34658, // 水蓝范围
        BlizzardCyanAoE = 34659, // 冰青范围
        EarthYellowAoE = 34660, // 土黄范围
        ThunderMagentaAoE = 34661, // 暴雷品红范围

        HolyWhite = 34662, // 白之圣彩
        CometBlack = 34663, // 黑彗星
        RainbowDrip = 34688, // 彩虹滴落

        CreatureMotif = 34689, // 生物画
        PomMotif = 34664, // 绒球画
        WingMotif = 34665, // 翼画
        ClawMotif = 34666, // 爪画
        MawMotif = 34667, // 口画
        LivingMuse = 35347, // 活画
        PomMuse = 34670, // 绒球缪斯
        WingedMuse = 34671, // 翼缪斯
        ClawedMuse = 34672, // 爪缪斯
        FangedMuse = 34673, // 牙缪斯
        MogOftheAges = 34676, // 莫古年代记
        Retribution = 34677, // 报应

        WeaponMotif = 34690, // 武器画
        HammerMotif = 34668, // 锤画
        SteelMuse = 35348, // 钢铁缪斯
        StrikingMuse = 34674, // 打击缪斯
        HammerStamp = 34678, // 锤印
        HammerBrush = 34679, // 锤笔
        PolishingHammer = 34680, // 抛光锤

        LandscapeMotif = 34691, // 风景画
        StarrySkyMotif = 34669, // 星空画
        ScenicMuse = 35349, // 风景缪斯
        StarryMuse = 34675, // 星彩缪斯
        StarPrism = 34681, // 星棱

        SubstractivePalette = 34683, // 减色盘
        Smudge = 34684, // 涂抹
        TemperaCoat = 34685, // 颜料涂层
        TemperaGrassa = 34686; // 厚涂颜料

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            SubstractivePalette = 3674, // 减色盘
            Aetherhues1 = 3675, // 以太色调1
            Aetherhues2 = 3676, // 以太色调2
            RainbowReady = 3679, // 彩虹就绪
            HammerReady = 3680, // 锤子就绪
            StarPrismReady = 3681, // 星棱就绪
            Hyperfantasia = 3688, // 空想
            Inspiration = 3689, // 灵感
            SubstractiveReady = 3690, // 减色就绪
            MonochromeTones = 3691; // 单色调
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
            FireRedST = 1, // 火红单体
            AeroGreenST = 5, // 风绿单体
            TemperaCoat = 10, // 颜料涂层
            WaterBlueST = 15, // 水蓝单体
            Smudge = 20, // 涂抹
            FireRedAoE = 25, // 火红范围
            CreatureMotif = 30, // 生物画
            PomMotif = 30, // 绒球画
            WingMotif = 30, // 翼画
            PomMuse = 30, // 绒球缪斯
            WingedMuse = 30, // 翼缪斯
            MogOftheAges = 30, // 莫古年代记
            AeroGreenAoE = 35, // 风绿范围
            WaterBlueAoE = 45, // 水蓝范围
            HammerMotif = 50, // 锤画
            HammerStamp = 50, // 锤印
            WeaponMotif = 50, // 武器画
            StrikingMuse = 50, // 打击缪斯
            SubstractivePalette = 60, // 减色盘
            BlizzardCyan = 60, // 冰青
            EarthYellow = 60, // 土黄
            ThunderMagenta = 60, // 暴雷品红
            ExtraBlizzardCyan = 60, // 额外冰青
            ExtraEarthYellow = 60, // 额外土黄
            ExtraThunderMagenta = 60, // 额外暴雷品红
            StarrySkyMotif = 70, // 星空画
            LandscapeMotif = 70, // 风景画
            HolyWhite = 80, // 白之圣彩
            HammerBrush = 86, // 锤笔
            PolishingHammer = 86, // 抛光锤
            TemperaGrassa = 88, // 厚涂颜料
            CometBlack = 90, // 黑彗星
            RainbowDrip = 92, // 彩虹滴落
            ClawMotif = 96, // 爪画
            MawMotif = 96, // 口画
            ClawedMuse = 96, // 爪缪斯
            FangedMuse = 96, // 牙缪斯
            StarryMuse = 70, // 星彩缪斯
            Retribution = 96, // 报应
            StarPrism = 100; // 星棱
    }

    // ============================================================================
// 【连招逻辑区】5 个 class 对应配置里的 5 个开关（Preset）：
//   1. 减色盘一键   —— 火红单体/AoE 在减色盘期间切到冰青对应技能
//   2. 生物画一键   —— 莫古可用优先，其次画布已画出活画缪斯
//   3. 武器画一键   —— 画布已画出打击缪斯，否则锤就绪出锤印连段
//   4. 风景画一键   —— 星棱就绪优先，其次画布已画出风景缪斯；风景缪斯键同样出星棱
//   5. 圣彩/黑彗星  —— 单色调期间白之圣彩切黑彗星
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class PictomancerSubtractiveCombo : CustomCombo
    {
        protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.PictomancerSubtractiveCombo;

        protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
        {
            if (actionID == PCT.FireRedST)
                return HasEffect(PCT.Buffs.SubstractivePalette)
                    ? OriginalHook(PCT.BlizzardCyanST)
                    : OriginalHook(PCT.FireRedST);

            if (actionID == PCT.FireRedAoE)
                return HasEffect(PCT.Buffs.SubstractivePalette)
                    ? OriginalHook(PCT.BlizzardCyanAoE)
                    : OriginalHook(PCT.FireRedAoE);

            return actionID;
        }
    }

    internal class PictomancerHolyCometCombo : CustomCombo
    {
        protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.PictomancerHolyCometCombo;

        protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
        {
            if (actionID == PCT.HolyWhite && HasEffect(PCT.Buffs.MonochromeTones))
                return PCT.CometBlack;

            return actionID;
        }
    }

    internal class PictomancerCreatureMotifCombo : CustomCombo
    {
        protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.PictomancerCreatureMotifCombo;

        protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
        {
            if (actionID != PCT.CreatureMotif)
                return actionID;

            var gauge = GetJobGauge<PCTGauge>();

            // ① 莫古年代记/报应可用时优先
            if (CanUseAction(OriginalHook(PCT.MogOftheAges)) &&
                (gauge.MooglePortraitReady || gauge.MadeenPortraitReady) &&
                IsCooldownUsable(PCT.MogOftheAges))
            {
                return OriginalHook(PCT.MogOftheAges);
            }

            // ② 画布已画 → 活画缪斯（OriginalHook 会给出对应的绒球/翼/爪/牙缪斯）
            if (OriginalHook(PCT.LivingMuse) != PCT.LivingMuse)
                return OriginalHook(PCT.LivingMuse);

            return actionID;
        }
    }

    internal class PictomancerWeaponMotifCombo : CustomCombo
    {
        protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.PictomancerWeaponMotifCombo;

        protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
        {
            if (actionID != PCT.WeaponMotif)
                return actionID;

            var gauge = GetJobGauge<PCTGauge>();

            // ① 画布已画 → 打击缪斯
            if (gauge.WeaponMotifDrawn)
                return PCT.StrikingMuse;

            // ② 锤就绪 → 锤印连段（OriginalHook 推进锤笔/抛光锤）
            if (HasEffect(PCT.Buffs.HammerReady))
                return OriginalHook(PCT.HammerStamp);

            return actionID;
        }
    }

    internal class PictomancerLandscapeMotifCombo : CustomCombo
    {
        protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.PictomancerLandscapeMotifCombo;

        protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
        {
            // ① 星棱就绪：风景画键 / 风景缪斯键都出星棱
            if (HasEffect(PCT.Buffs.StarPrismReady) &&
                (actionID == PCT.LandscapeMotif || actionID == PCT.ScenicMuse))
            {
                return OriginalHook(PCT.StarPrism);
            }

            // ② 画布已画 → 风景缪斯
            if (actionID == PCT.LandscapeMotif)
            {
                var gauge = GetJobGauge<PCTGauge>();
                if (gauge.LandscapeMotifDrawn)
                    return OriginalHook(PCT.ScenicMuse);
            }

            return actionID;
        }
    }
}
