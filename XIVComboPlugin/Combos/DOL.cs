using Dalamud.Game.ClientState.Conditions;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】DOL（采集职业）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 本文件仅提供职业数据常量（无独立连招类），连招逻辑可能在其他文件或未启用。
// ============================================================================
internal static class DOL
{
    /// <summary>基础职业课 ID（如格斗家之于武僧）</summary>
    public const byte ClassID = 0;
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 51;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        AgelessWords = 215, // 不老之言
        SolidReason = 232, // 坚实理由
        Cast = 289, // 施法
        Hook = 296, // 钓钩
        CastLight = 2135, // 光之施法
        Snagging = 4100, // 索具
        SurfaceSlap = 4595, // 水面拍击
        Gig = 7632, // 鱼叉
        VeteranTrade = 7906, // 老兵交易
        NaturesBounty = 7909, // 自然恩惠
        Salvage = 7910, // 打捞
        MinWiseToTheWorld = 26521, // 采矿世界贤者
        BtnWiseToTheWorld = 26522, // 采掘世界贤者
        ElectricCurrent = 26872, // 电流
        PrizeCatch = 26806, // 大奖捕获
        Rest = 37047; // 休息

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            EurekaMoment = 2765; // 尤里卡时刻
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
            Cast = 1, // 施法
            Hook = 1, // 钓钩
            Snagging = 36, // 索具
            Gig = 61, // 鱼叉
            Salvage = 67, // 打捞
            VeteranTrade = 63, // 老兵交易
            NaturesBounty = 69, // 自然恩惠
            SurfaceSlap = 71, // 水面拍击
            PrizeCatch = 81, // 大奖捕获
            WiseToTheWorld = 90; // 世界贤者
    }
}
