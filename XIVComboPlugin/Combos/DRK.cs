using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】DRK（暗黑骑士）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class DRK
{
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 32;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        HardSlash = 3617, // 重劈
        Unleash = 3621, // 释放
        SyphonStrike = 3623, // 灵魂斩
        Grit = 3629, // 残暴
        Souleater = 3632, // 噬魂
        BloodWeapon = 3625, // 血之武器
        SaltedEarth = 3639, // 腐地
        AbyssalDrain = 3641, // 深渊吸取
        CarveAndSpit = 3643, // 剜肉
        Quietus = 7391, // 静寂
        Bloodspiller = 7392, // 血溅
        FloodOfDarkness = 16466, // 暗黑波动
        EdgeOfDarkness = 16467, // 暗黑刃
        StalwartSoul = 16468, // 坚定魂
        FloodOfShadow = 16469, // 阴影波动
        EdgeOfShadow = 16470, // 阴影刃
        LivingShadow = 16472, // 活魂
        SaltAndDarkness = 25755, // 腐暗
        Shadowbringer = 25757, // 暗影使者
        GritRemoval = 32067, // 残暴解除
        Delirium = 7390, // 狂乱
        ScarletDelirium = 36928, // 猩红狂乱
        Comeuppance = 36929, // 报应
        Torcleaver = 36930, // 托尔克雷瓦
        Impalement = 36931, // 贯穿
        Disesteem = 36932; // 蔑视

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            BloodWeapon = 742, // 血之武器
            Grit = 743, // 残暴
            Darkside = 751, // 暗黑
            Delirium = 1972, // 狂乱
            ScarletDelirium = 3836, // 猩红狂乱
            Scorn = 3837; // 蔑视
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
            SyphonStrike = 2, // 灵魂斩
            Grit = 10, // 残暴
            Souleater = 26, // 噬魂
            FloodOfDarkness = 30, // 暗黑波动
            BloodWeapon = 35, // 血之武器
            EdgeOfDarkness = 40, // 暗黑刃
            StalwartSoul = 40, // 坚定魂
            SaltedEarth = 52, // 腐地
            AbyssalDrain = 56, // 深渊吸取
            CarveAndSpit = 60, // 剜肉
            Bloodspiller = 62, // 血溅
            Quietus = 64, // 静寂
            Delirium = 68, // 狂乱
            Shadow = 74, // 暗影
            LivingShadow = 80, // 活魂
            SaltAndDarkness = 86, // 腐暗
            Shadowbringer = 90, // 暗影使者
            ScarletDelirium = 96, // 猩红狂乱
            Comeuppance = 96, // 报应
            Torcleaver = 96, // 托尔克雷瓦
            Impalement = 96, // 贯穿
            Disesteem = 100; // 蔑视
    }
}

// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class DarkSouleater : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.DrkAny;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == DRK.Souleater)
        {
            if (IsEnabled(CustomComboPreset.DarkSouleaterCombo))
            {
                if (comboTime > 0)
                {
                    if (lastComboMove == DRK.SyphonStrike && level >= DRK.Levels.Souleater)
                    {                       
                        return DRK.Souleater;
                    }

                    if (lastComboMove == DRK.HardSlash && level >= DRK.Levels.SyphonStrike)
                        return DRK.SyphonStrike;
                }

                return DRK.HardSlash;
            }
        }

        return actionID;
    }
}

internal class DarkStalwartSoul : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.DarkStalwartSoulCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == DRK.StalwartSoul)
		{
			if (lastComboMove == DRK.Unleash && level >= DRK.Levels.StalwartSoul)
				return DRK.StalwartSoul;
            return DRK.Unleash;
        }

        return actionID;
    }
}

