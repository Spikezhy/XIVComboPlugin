using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】RDM（赤魔法师）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class RDM
{
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 35;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        Jolt = 7503, // 震荡
        Riposte = 7504, // 还击
        Verthunder = 7505, // 赤闪
        Veraero = 7507, // 赤风
        Scatter = 7509, // 散飞
        Verfire = 7510, // 赤火
        Verstone = 7511, // 赤石
        Zwerchhau = 7512, // 斩击
        Moulinet = 7513, // 穆里内
        Vercure = 7514, // 赤治疗
        Redoublement = 7516, // 连续剑
        Fleche = 7517, // 飞刺
        Acceleration = 7518, // 加速
        ContreSixte = 7519, // 反击六式
        Embolden = 7520, // 鼓舞
        Manafication = 7521, // 魔力化
        Verraise = 7523, // 赤复活
        Jolt2 = 7524, // 震荡二型
        Verflare = 7525, // 赤炎
        Verholy = 7526, // 赤神圣
        EnchantedRiposte = 7527, // 附魔还击
        EnchantedZwerchhau = 7528, // 附魔斩击
        EnchantedRedoublement = 7529, // 附魔连续剑
        Verthunder2 = 16524, // 赤闪二型
        Veraero2 = 16525, // 赤风二型
        Impact = 16526, // 冲击
        Scorch = 16530, // 焦热
        Verthunder3 = 25855, // 赤闪三型
        Veraero3 = 25856, // 赤风三型
        Resolution = 25858, // 终结
        ViceOfThorns = 37005, // 荆棘之恶
        GrandImpact = 37006, // 大冲击
        Prefulgence = 37007; // 预兆

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            Swiftcast = 167, // 加速
            VerfireReady = 1234, // 赤火就绪
            VerstoneReady = 1235, // 赤石就绪
            Acceleration = 1238, // 加速
            Dualcast = 1249, // 双重咏唱
            LostChainspell = 2560, // 失落链咒
            ThornedFlourish = 3876, // 荆棘百花
            GrandImpactReady = 3877, // 大冲击就绪
            PrefulgenceReady = 3878; // 预兆就绪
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
            Jolt = 2, // 震荡
            Verthunder = 4, // 赤闪
            Veraero = 10, // 赤风
            Scatter = 15, // 散飞
            Zwerchhau = 35, // 斩击
            Fleche = 45, // 飞刺
            Redoublement = 50, // 连续剑
            Acceleration = 50, // 加速
            Vercure = 54, // 赤治疗
            ContreSixte = 56, // 反击六式
            Embolden = 58, // 鼓舞
            Manafication = 60, // 魔力化
            Jolt2 = 62, // 震荡二型
            Verraise = 64, // 赤复活
            Impact = 66, // 冲击
            Verflare = 68, // 赤炎
            Verholy = 70, // 赤神圣
            Scorch = 80, // 焦热
            Veraero3 = 82, // 赤风三型
            Verthunder3 = 82, // 赤闪三型
            Resolution = 90, // 终结
            ViceOfThorns = 92, // 荆棘之恶
            GrandImpact = 96, // 大冲击
            Prefulgence = 100; // 预兆
    }
}


// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class RedMageVeraeroVerthunder2 : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.RedMageAoEFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == RDM.Veraero2 || actionID == RDM.Verthunder2)
        {
            if (level >= RDM.Levels.Scatter && (HasEffect(RDM.Buffs.Dualcast) || HasEffect(RDM.Buffs.Acceleration) || HasEffect(RDM.Buffs.Swiftcast) || HasEffect(RDM.Buffs.LostChainspell)))
                return OriginalHook(RDM.Scatter);
        }

        return actionID;
    }
}

internal class RedMageRedoublementMoulinet : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.RedMageMeleeCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == RDM.Redoublement)
        {
            if (lastComboMove == RDM.Zwerchhau && level >= RDM.Levels.Redoublement)
                // Enchanted
                return OriginalHook(RDM.Redoublement);

            if ((lastComboMove == RDM.Riposte || lastComboMove == RDM.EnchantedRiposte) && level >= RDM.Levels.Zwerchhau)
                // Enchanted
                return OriginalHook(RDM.Zwerchhau);

            // Enchanted
            return OriginalHook(RDM.Riposte);
        }

        return actionID;
    }
}

internal class RedMageVerstoneVerfire : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.RedMageVerprocFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == RDM.Verstone)
        {
            if (HasEffect(RDM.Buffs.VerstoneReady) && !CanUseAction(RDM.Scorch) && !CanUseAction(RDM.Resolution))
                return OriginalHook(RDM.Verstone);

            return (OriginalHook(RDM.Jolt), this.Tint);
        }

        if (actionID == RDM.Verfire)
		{
			if (HasEffect(RDM.Buffs.VerfireReady) && !CanUseAction(RDM.Scorch) && !CanUseAction(RDM.Resolution))
				return OriginalHook(RDM.Verfire);

            // Jolt — shares the Verstone color unless the separate Verfire color is enabled.
            var tint = IsEnabled(CustomComboPreset.RedMageVerprocVerfireTint)
                ? GetTint(CustomComboPreset.RedMageVerprocVerfireTint)
                : this.Tint;
            return (OriginalHook(RDM.Jolt), tint);
        }

        return actionID;
    }
}
