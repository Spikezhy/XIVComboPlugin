namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】DOH（生产职业）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 本文件仅提供职业数据常量（无独立连招类），连招逻辑可能在其他文件或未启用。
// ============================================================================
internal static class DOH
{
    /// <summary>基础职业课 ID（如格斗家之于武僧）</summary>
    public const byte ClassID = 0;
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 50;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        Placeholder = 0; // 占位符

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            Placeholder = 0; // 占位符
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
            Placeholder = 0; // 占位符
    }
}
