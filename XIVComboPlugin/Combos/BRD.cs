using Dalamud.Game.ClientState.JobGauge.Enums;
using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】BRD（吟游诗人）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class BRD
{
    /// <summary>基础职业课 ID（如格斗家之于武僧）</summary>
    public const byte ClassID = 5;
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 23;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        HeavyShot = 97, // 强力射击
        StraightShot = 98, // 直射
        VenomousBite = 100, // 毒咬箭
        RagingStrikes = 101, // 狂怒箭
        QuickNock = 106, // 扫射
        Barrage = 107, // 纷乱箭
        Bloodletter = 110, // 血箭
        Windbite = 113, // 风蚀箭
        MagesBallad = 114, // 魔导诗
        ArmysPaeon = 116, // 军歌
        RainOfDeath = 117, // 死亡雨
        BattleVoice = 118, // 战斗之声
        EmpyrealArrow = 3558, // 天穹箭
        WanderersMinuet = 3559, // 旅人小步舞曲
        IronJaws = 3560, // 铁颚
        Sidewinder = 3562, // 侧卫蛇
        PitchPerfect = 7404, // 完美音高
        CausticBite = 7406, // 腐蚀箭
        Stormbite = 7407, // 暴风箭
        RefulgentArrow = 7409, // 闪矢
        BurstShot = 16495, // 爆发射击
        ApexArrow = 16496, // 顶峰箭
        Shadowbite = 16494, // 影咬
        Ladonsbite = 25783, // 拉冬咬
        BlastArrow = 25784, // 爆裂箭
        RadiantFinale = 25785, // 光辉终曲
        WideVolley = 36974, // 广域射击
        HeartbreakShot = 36975, // 碎心弹
        ResonantArrow = 36976, // 共鸣箭
        RadiantEncore = 36977; // 光辉安可

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            StraightShotReady = 122, // 直射就绪
            Barrage = 128, // 纷乱箭
            WanderersMinuet = 2009, // 旅人小步舞曲
            BlastShotReady = 2692, // 爆发射击就绪
            ShadowbiteReady = 3002, // 影咬就绪
            HawksEye = 3861, // 鹰眼
            ResonantArrowReady = 3862, // 共鸣箭就绪
            RadiantEncoreReady = 3863; // 光辉安可就绪
    }

    /// <summary>目标 Debuff 状态 ID：判断目标身上是否有流血/易伤等</summary>
    public static class Debuffs
    {
        public const ushort
            VenomousBite = 124, // 毒咬箭
            Windbite = 129, // 风蚀箭
            CausticBite = 1200, // 腐蚀箭
            Stormbite = 1201; // 暴风箭
    }

    /// <summary>解锁等级表：等级不够时不升级替换，避免低级号拿到高级技能</summary>
    public static class Levels
    {
        public const byte
            StraightShot = 2, // 直射
            RagingStrikes = 4, // 狂怒箭
            VenomousBite = 6, // 毒咬箭
            Bloodletter = 12, // 血箭
            WideVolley = 25, // 广域射击
            MagesBallad = 30, // 魔导诗
            Windbite = 30, // 风蚀箭
            Barrage = 38, // 纷乱箭
            ArmysPaeon = 40, // 军歌
            RainOfDeath = 45, // 死亡雨
            BattleVoice = 50, // 战斗之声
            WanderersMinuet = 52, // 旅人小步舞曲
            PitchPerfect = 52, // 完美音高
            EmpyrealArrow = 54, // 天穹箭
            IronJaws = 56, // 铁颚
            Sidewinder = 60, // 侧卫蛇
            BiteUpgrade = 64, // 咬击升级
            RefulgentArrow = 70, // 闪矢
            Shadowbite = 72, // 影咬
            BurstShot = 76, // 爆发射击
            ApexArrow = 80, // 顶峰箭
            Ladonsbite = 82, // 拉冬咬
            BlastShot = 86, // 爆发射击
            RadiantFinale = 90, // 光辉终曲
            HeartbreakShot = 92, // 碎心弹
            ResonantArrow = 96, // 共鸣箭
            RadiantEncore = 100; // 光辉安可
    }
}

// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class BardHeavyShot : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.BardStraightShotUpgradeFeature;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == BRD.HeavyShot || actionID == BRD.BurstShot)
        {
            if (level >= BRD.Levels.StraightShot && (HasEffect(BRD.Buffs.HawksEye) || HasEffect(BRD.Buffs.Barrage)))
                // Refulgent Arrow
                return OriginalHook(BRD.StraightShot);
        }

        return actionID;
    }
}

internal class BardQuickNock : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.BrdAny;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == BRD.QuickNock || actionID == BRD.Ladonsbite)
        {
            if (IsEnabled(CustomComboPreset.BardShadowbiteFeature) && level >= BRD.Levels.WideVolley)
            {
                if (HasEffect(BRD.Buffs.HawksEye) || HasEffect(BRD.Buffs.Barrage))
                    return OriginalHook(BRD.WideVolley);
            }
        }

        return actionID;
    }
}
