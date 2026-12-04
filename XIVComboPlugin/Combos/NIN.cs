using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】NIN（忍者）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class NIN
{
    /// <summary>基础职业课 ID（如格斗家之于武僧）</summary>
    public const byte ClassID = 29;
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 30;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        SpinningEdge = 2240, // 旋刃
        GustSlash = 2242, // 强袭
        Hide = 2245, // 隐匿
        Assassinate = 8814, // 暗杀
        Mug = 2248, // 夺取
        DeathBlossom = 2254, // 死亡绽放
        AeolianEdge = 2255, // 旋风刃
        TrickAttack = 2258, // 背刺
        Ninjutsu = 2260, // 忍术
        Kassatsu = 2264, // 活杀
        Suiton = 2271, // 水遁
        ArmorCrush = 3563, // 碎甲
        DreamWithinADream = 3566, // 梦中之梦
        Hellfrog = 7401, // 地狱蛙
        Bhavacakra = 7402, // 轮回
        TenChiJin = 7403, // 天地人
        HakkeMujinsatsu = 16488, // 八卦·无尽杀阵
        Meisui = 16489, // 冥水
        Bunshin = 16493, // 分身
        Huraijin = 25876, // 风来刃
        PhantomKamaitachi = 25774, // 幻镰
        ForkedRaiju = 25777, // 分叉雷兽
        FleetingRaiju = 25778, // 瞬雷兽
        Dokumori = 36957, // 毒盛

        // Ninjutsu
        Ten = 2259, // 天（普通版，带充能）
        Chi = 2261, // 地
        Jin = 2263, // 人
        TenMudra = 18805, // 天（无CD版，忍术施放中出现）
        ChiMudra = 18806, // 地（无CD版）
        JinMudra = 18807; // 人（无CD版）

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            Mudra = 496, // 忍术印
            Kassatsu = 497, // 活杀
            Suiton = 507, // 水遁
            Hidden = 614, // 隐匿
            Bunshin = 1954, // 分身
            RaijuReady = 2690, // 雷兽就绪
            ShadowWalker = 3848, // 影行者
            Higi = 3850; // 秘技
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
            GustSlash = 4, // 强袭
            Hide = 10, // 隐匿
            Mug = 15, // 夺取
            TrickAttack = 18, // 背刺
            AeolianEdge = 26, // 旋风刃
            Ninjutsu = 30, // 忍术
            Suiton = 45, // 水遁
            Kassatsu = 50, // 活杀
            HakkeMujinsatsu = 52, // 八卦·无尽杀阵
            ArmorCrush = 54, // 碎甲
            Huraijin = 60, // 风来刃
            Hellfrog = 62, // 地狱蛙
            Dokumori = 66, // 毒盛
            Bhavacakra = 68, // 轮回
            TenChiJin = 70, // 天地人
            Meisui = 72, // 冥水
            EnhancedKassatsu = 76, // 强化活杀
            Bunshin = 80, // 分身
            PhantomKamaitachi = 82, // 幻镰
            Raiju = 90, // 雷兽
            KunaisBane = 92, // 苦无之灾
            TenriJindo = 100; // 天轮仁道
    }
}

// ============================================================================
// 【连招逻辑区】下面每个 class 对应配置里的一条开关（Preset）
// Invoke：热键被查询时调用，按 上一击/连招计时/等级/Buff 决定返回哪个 ActionID
// 返回原 actionID = 不替换；返回新 ID = 图标和实际释放都变成那个技能
// ============================================================================
internal class NinjaAeolianEdge : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.NinAny;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == NIN.AeolianEdge)
        {
            var gauge = GetJobGauge<NINGauge>();

            if (IsEnabled(CustomComboPreset.NinjaAeolianEdgeCombo))
            {
                if (lastComboMove == NIN.GustSlash && level >= NIN.Levels.AeolianEdge)
                    return NIN.AeolianEdge;

                // Spinning Edge and Gust Slash are shared with the Armor Crush combo — tint both steps.
                if (lastComboMove == NIN.SpinningEdge && level >= NIN.Levels.GustSlash)
                    return (NIN.GustSlash, GetTint(CustomComboPreset.NinjaAeolianEdgeCombo));

                return (NIN.SpinningEdge, GetTint(CustomComboPreset.NinjaAeolianEdgeCombo));
            }
        }

        return actionID;
    }
}

internal class NinjaArmorCrush : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.NinAny;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == NIN.ArmorCrush)
        {
            if (IsEnabled(CustomComboPreset.NinjaArmorCrushCombo))
            {
                if (lastComboMove == NIN.GustSlash && level >= NIN.Levels.ArmorCrush)
                    return NIN.ArmorCrush;

                // Spinning Edge and Gust Slash are shared with the Aeolian Edge combo — tint both steps.
                if (lastComboMove == NIN.SpinningEdge && level >= NIN.Levels.GustSlash)
                    return (NIN.GustSlash, GetTint(CustomComboPreset.NinjaArmorCrushCombo));

                return (NIN.SpinningEdge, GetTint(CustomComboPreset.NinjaArmorCrushCombo));
            }
        }

        return actionID;
    }
}

internal class NinjaHakkeMujinsatsu : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.NinAny;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID == NIN.HakkeMujinsatsu)
        {

            if (IsEnabled(CustomComboPreset.NinjaHakkeMujinsatsuCombo))
            {
                if (lastComboMove == NIN.DeathBlossom && level >= NIN.Levels.HakkeMujinsatsu)
                    return NIN.HakkeMujinsatsu;

                return NIN.DeathBlossom;
            }
        }

        return actionID;
    }
}