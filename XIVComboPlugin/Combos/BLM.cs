using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】BLM（黑魔法师）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class BLM
{
    /// <summary>基础职业课 ID（如格斗家之于武僧）</summary>
    public const byte ClassID = 7;
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 25;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        Fire = 141, // 火炎
        Blizzard = 142, // 冰刃
        Thunder = 144, // 暴雷
        Fire2 = 147, // 烈火二型
        Transpose = 149, // 移转
        Fire3 = 152, // 烈火三型
        Thunder3 = 153, // 暴雷三型
        Blizzard3 = 154, // 冰封三型
        Scathe = 156, // 震散
        Freeze = 159, // 冰冻
        Flare = 162, // 核爆
        LeyLines = 3573, // 魔纹
        Sharpcast = 3574, // 锐cast
        Triplecast = 7421, // 三连咏唱
        Blizzard4 = 3576, // 冰晶
        Fire4 = 3577, // 炽炎
        BetweenTheLines = 7419, // 行间
        Thunder4 = 7420, // 暴雷四型
        Despair = 16505, // 绝望
        UmbralSoul = 16506, // 暗魂
        Xenoglossy = 16507, // 异言
        Blizzard2 = 25793, // 冰封二型
        HighFire2 = 25794, // 高级烈火二型
        HighBlizzard2 = 25795, // 高级冰封二型
        Paradox = 25797, // 悖论
        Retrace = 36988, // 再踏
        FlareStar = 36989; // 炎星

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            Thundercloud = 164, // 雷云
            Firestarter = 165, // 火计
            Swiftcast = 167, // 加速
            LeyLines = 737, // 魔纹
            Sharpcast = 867, // 锐cast
            Triplecast = 1211, // 三连咏唱
            EnhancedFlare = 2960; // 强化核爆
    }

    /// <summary>目标 Debuff 状态 ID：判断目标身上是否有流血/易伤等</summary>
    public static class Debuffs
    {
        public const ushort
            Thunder = 161, // 暴雷
            Thunder3 = 163; // 暴雷三型
    }

    /// <summary>解锁等级表：等级不够时不升级替换，避免低级号拿到高级技能</summary>
    public static class Levels
    {
        public const byte
            Fire3 = 35, // 烈火三型
            Blizzard3 = 35, // 冰封三型
            Freeze = 40, // 冰冻
            Thunder3 = 45, // 暴雷三型
            Flare = 50, // 核爆
            Sharpcast = 54, // 锐cast
            Blizzard4 = 58, // 冰晶
            Fire4 = 60, // 炽炎
            BetweenTheLines = 62, // 行间
            Despair = 72, // 绝望
            UmbralSoul = 35, // 暗魂
            Xenoglossy = 80, // 异言
            HighFire2 = 82, // 高级烈火二型
            HighBlizzard2 = 82, // 高级冰封二型
            EnhancedSharpcast2 = 88, // 强化锐cast二式
            Paradox = 90, // 悖论
            Retrace = 96, // 再踏
            FlareStar = 100; // 炎星
    }

    public static class MpCosts
    {
        public const ushort
            Fire2 = 3000, // 烈火二型
            Flare = 800; // 核爆
    }
}

// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class BlackFireBlizzard4 : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.BlackEnochianFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == BLM.Fire4 || actionID == BLM.Blizzard4)
        {
            var gauge = GetJobGauge<BLMGauge>();

            if (gauge.InAstralFire)
            {
                return BLM.Fire4;
            }

            if (gauge.InUmbralIce)
            {
                return BLM.Blizzard4;
            }
        }

		if (actionID == BLM.Freeze || actionID == BLM.Flare)
		{
			var gauge = GetJobGauge<BLMGauge>();

				if (level >= BLM.Levels.Freeze && gauge.InUmbralIce)
					return BLM.Freeze;

				if (level >= BLM.Levels.Flare && gauge.InAstralFire)
					return BLM.Flare;
		}

		return actionID;
	}
}
