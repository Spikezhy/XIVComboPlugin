namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】BST（驯兽师）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class BST
{
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 43;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        SmashAxe = 44879, // 碎斧
        AxebladeBite = 44883, // 斧刃咬
        Shieldsplitter = 44885; // 盾裂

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
            SmashAxe = 1, // 碎斧
            AxebladeBite = 2, // 斧刃咬
            Shieldsplitter = 12; // 盾裂
    }
}

// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class BeastShieldsplitter : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.BstAny;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == BST.Shieldsplitter)
        {
            if (IsEnabled(CustomComboPreset.BeastmasterShieldsplitterCombo))
            {
                if (comboTime > 0)
                {
                    if (lastComboMove == BST.AxebladeBite && level >= BST.Levels.Shieldsplitter)
                    {
                        return BST.Shieldsplitter;
                    }

                    if (lastComboMove == BST.SmashAxe && level >= BST.Levels.AxebladeBite)
                        return BST.AxebladeBite;
                }

                return BST.SmashAxe;
            }
        }

        return actionID;
    }
}
