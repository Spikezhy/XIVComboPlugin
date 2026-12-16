using System.Collections;
using Dalamud.Game.ClientState.JobGauge.Enums;
using Dalamud.Game.ClientState.JobGauge.Types;

namespace XIVCombo.Combos;

// ============================================================================
// 【职业数据区】VPR（蝰蛇剑士）
// 下面 const 赋值都是游戏内固定编号，供连招逻辑引用，不是业务变量：
//   · JobID / ClassID —— 职业编号，插件用它判断「当前是不是这个职业」
//   · 技能常量 (uint)  —— ActionID：技能在游戏里的唯一 ID（替换图标/判定连招用）
//   · Buffs           —— 自身状态效果 ID（HasEffect(...) 判断用）
//   · Debuffs         —— 目标身上的状态 ID（目标是否有 DoT 等）
//   · Levels          —— 该技能解锁等级（等级不够时不能替换成高级技能）
// 文件下半部分的 class : CustomCombo 才是真正的连招状态机。
// ============================================================================
internal static class VPR
{
    /// <summary>职业 ID（用于职业匹配门禁）</summary>
    public const byte JobID = 41;

    /// <summary>技能 ActionID：热键上放的技能在游戏数据库中的编号</summary>
    public const uint
        SteelFangs = 34606, // 钢牙
        ReavingFangs = 34607, // 夺牙
        HuntersSting = 34608, // 猎人刺
        SwiftskinsSting = 34609, // 迅皮刺
        FlankstingStrike = 34610, // 侧面刺击
        FlanksbaneFang = 34611, // 侧面破牙
        HindstingStrike = 34612, // 后刺击
        HindsbaneFang = 34613, // 后破牙

        SteelMaw = 34614, // 钢口
        ReavingMaw = 34615, // 夺口
        HuntersBite = 34616, // 猎人咬
        SwiftskinsBite = 34617, // 迅皮咬
        JaggedMaw = 34618, // 锯齿口
        BloodiedMaw = 34619, // 血口

        Vicewinder = 34620, // 恶缠
        HuntersCoil = 34621, // 猎人盘
        SwiftskinsCoil = 34622, // 迅皮盘
        VicePit = 34623, // 恶之渊
        HuntersDen = 34624, // 猎人巢
        SwiftskinsDen = 34625, // 迅皮巢

        SerpentsTail = 35920, // 蛇尾
        DeathRattle = 34634, // 死亡响尾
        LastLash = 34635, // 最后一击
        Twinfang = 35921, // 双牙
        Twinblood = 35922, // 双血
        TwinfangBite = 34636, // 双牙咬
        TwinfangThresh = 34638, // 双牙踩
        TwinbloodBite = 34637, // 双血咬
        TwinbloodThresh = 34639, // 双血踩

        UncoiledFury = 34633, // 解缠狂怒
        UncoiledTwinfang = 34644, // 解缠双牙
        UncoiledTwinblood = 34645, // 解缠双血

        SerpentsIre = 34647, // 蛇怒
        Reawaken = 34626, // 再醒
        FirstGeneration = 34627, // 第一世代
        SecondGeneration = 34628, // 第二世代
        ThirdGeneration = 34629, // 第三世代
        FourthGeneration = 34630, // 第四世代
        Ouroboros = 34631, // 衔尾蛇
        FirstLegacy = 34640, // 第一遗产
        SecondLegacy = 34641, // 第二遗产
        ThirdLegacy = 34642, // 第三遗产
        FourthLegacy = 34643, // 第四遗产

        WrithingSnap = 34632, // 扭咬
        Slither = 34646; // 滑行

    /// <summary>自身 Buff 状态 ID：连招里判断「身上有没有这个 buff」</summary>
    public static class Buffs
    {
        public const ushort
            FlankstungVenom = 3645, // 侧刺毒
            FlanksbaneVenom = 3646, // 侧破毒
            HindstungVenom = 3647, // 后刺毒
            HindsbaneVenom = 3648, // 后破毒
            GrimhuntersVenom = 3649, // 阴森猎人毒
            GrimskinsVenom = 3650, // 阴森皮毒
            HuntersVenom = 3657, // 猎人毒
            SwiftskinsVenom = 3658, // 迅皮毒
            FellhuntersVenom = 3659, // 凶猎人毒
            FellskinsVenom = 3660, // 凶皮毒
            PoisedForTwinfang = 3665, // 准备双牙
            PoisedForTwinblood = 3666, // 准备双血
            HuntersInstinct = 3668, // 猎人本能
            Swiftscaled = 3669, // 迅鳞
            Reawakened = 3670, // 再醒中
            ReadyToReawaken = 3671, // 准备再醒
            HonedSteel = 3672, // 磨钢
            HonedReavers = 3772; // 磨夺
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
            SteelFangs = 1, // 钢牙
            HuntersSting = 5, // 猎人刺
            ReavingFangs = 10, // 夺牙
            WrithingSnap = 15, // 扭咬
            SwiftskinsSting = 20, // 迅皮刺
            SteelMaw = 25, // 钢口
            Single3rdCombo = 30, // 单体第三连击
            ReavingMaw = 35, // 夺口
            Slither = 40, // 滑行
            HuntersBite = 40, // 猎人咬
            SwiftskinsBite = 45, // 迅皮咬
            AoE3rdCombo = 50, // 范围第三连击
            DeathRattle = 55, // 死亡响尾
            LastLash = 60, // 最后一击
            Vicewinder = 65, // 恶缠
            VicePit = 70, // 恶之渊
            TwinsSingle = 75, // 双体单体
            TwinsAoE = 80, // 双体范围
            UncoiledFury = 82, // 解缠狂怒
            SerpentsIre = 86, // 蛇怒
            EnhancedRattle = 88, // 强化响尾
            Reawaken = 90, // 再醒
            UncoiledTwins = 92, // 解缠双子
            Ouroboros = 96, // 衔尾蛇
            Legacies = 100; // 遗产
    }
}

// ============================================================================
// 【连招逻辑区】VPR 仅保留单体 / AoE 一键（旧的蛇尾替换、世代遗产 Feature 已并入）
//
// 一键优先级（单体 / AoE 同构）：
//   1. 再醒中 → 世代→遗产顺序（再醒键本身独立，不并入一键）
//   2. 蛇尾追击就绪 → 死亡响尾 / 最后一击
//   3. 连招中途 → 打完当前线
//   4. 断连/起手 → 按磨钢/磨夺剩余时间选线（阈值 15s）
// ============================================================================
internal class ViperSingleKeyCombo : CustomCombo
{
    /// <summary>强化 buff 剩余低于该秒数时，优先打对应路径，避免浪费强化。</summary>
    private const float PathBuffRefreshThreshold = 15f;

    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.ViperSingleKeyCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID != VPR.SteelFangs && actionID != VPR.ReavingFangs)
            return actionID;

        // —— ① 再醒：世代→遗产顺序（再醒键独立，此处只串连招段）——
        if (HasEffect(VPR.Buffs.Reawakened))
            return InvokeReawakenSequence(lastComboMove, level);

        // —— ② 蛇尾追击：死亡响尾 ——
        if (OriginalHook(VPR.SerpentsTail) == VPR.DeathRattle && CanUseAction(VPR.DeathRattle))
            return VPR.DeathRattle;

        // —— ③ 连招中途先打完当前线 ——
        if (comboTime > 0)
        {
            // 钢牙线：钢牙 → 猎人刺 → 三段（站位）
            if (lastComboMove == VPR.SteelFangs && level >= VPR.Levels.HuntersSting)
                return VPR.HuntersSting;

            if (lastComboMove == VPR.HuntersSting && level >= VPR.Levels.Single3rdCombo)
            {
                // 方案 A：按站位返回对应技能；站位提示开启时附加箭头+绿橙着色
                var pos = GetRelativePosition();
                var skill = pos == RelativePosition.Rear ? VPR.HindstingStrike : VPR.FlankstingStrike;
                return WithPositionalHint(skill, PositionalType.FlankOrRear);

                // 方案 B（备用）：固定侧面版
                // return VPR.FlankstingStrike;
            }

            // 夺牙线：夺牙 → 迅皮刺 → 三段（站位）
            if (lastComboMove == VPR.ReavingFangs && level >= VPR.Levels.SwiftskinsSting)
                return VPR.SwiftskinsSting;

            if (lastComboMove == VPR.SwiftskinsSting && level >= VPR.Levels.Single3rdCombo)
            {
                var pos = GetRelativePosition();
                var skill = pos == RelativePosition.Rear ? VPR.HindsbaneFang : VPR.FlanksbaneFang;
                return WithPositionalHint(skill, PositionalType.FlankOrRear);
            }
        }

        // —— ④ 起手/断连：按磨钢/磨夺剩余时间选线 ——
        return OriginalHook(SelectStarterPath(level));
    }

    /// <summary>
    /// 再醒段：遗产就绪则出遗产，否则按 lastComboMove 推进世代。
    /// 若游戏侧世代不写入 lastComboMove，需改用量谱/状态追踪（待游戏内验证）。
    /// </summary>
    private static uint InvokeReawakenSequence(uint lastComboMove, byte level)
    {
        // 遗产优先（蛇尾 hook 变成对应遗产时）
        if (level >= VPR.Levels.Legacies)
        {
            var tail = OriginalHook(VPR.SerpentsTail);
            if (tail is VPR.FirstLegacy or VPR.SecondLegacy or VPR.ThirdLegacy or VPR.FourthLegacy)
                return tail;
        }

        // 世代推进（含刚消费完遗产的推进）
        if (lastComboMove is VPR.FirstGeneration or VPR.FirstLegacy)
            return VPR.SecondGeneration;

        if (lastComboMove is VPR.SecondGeneration or VPR.SecondLegacy)
            return VPR.ThirdGeneration;

        if (lastComboMove is VPR.ThirdGeneration or VPR.ThirdLegacy)
            return VPR.FourthGeneration;

        if (lastComboMove is VPR.FourthGeneration or VPR.FourthLegacy)
            return level >= VPR.Levels.Ouroboros ? VPR.Ouroboros : VPR.FirstGeneration;

        // 再醒刚开始 / lastComboMove 未记录世代 → 第一世代
        return VPR.FirstGeneration;
    }

    /// <summary>
    /// 选线：优先打「强化即将过期」的那条；都有则取剩余更短；都没有默认钢牙。
    /// 磨钢由夺牙线施加、磨夺由钢牙线施加（强化对面起手）。
    /// </summary>
    private static uint SelectStarterPath(byte level)
    {
        if (level < VPR.Levels.ReavingFangs)
            return VPR.SteelFangs;

        var honedSteel = FindEffect(VPR.Buffs.HonedSteel);
        var honedReavers = FindEffect(VPR.Buffs.HonedReavers);

        var steelUrgent = honedSteel is not null && honedSteel.RemainingTime < PathBuffRefreshThreshold;
        var reavingUrgent = honedReavers is not null && honedReavers.RemainingTime < PathBuffRefreshThreshold;

        if (steelUrgent && !reavingUrgent)
            return VPR.SteelFangs;

        if (reavingUrgent && !steelUrgent)
            return VPR.ReavingFangs;

        // 都紧急或都不紧急：有强化的用强化；都有则取剩余更短
        if (honedSteel is not null && honedReavers is not null)
            return honedSteel.RemainingTime <= honedReavers.RemainingTime
                ? VPR.SteelFangs
                : VPR.ReavingFangs;

        if (honedSteel is not null)
            return VPR.SteelFangs;

        if (honedReavers is not null)
            return VPR.ReavingFangs;

        return VPR.SteelFangs;
    }
}

internal class ViperAoeSingleKeyCombo : CustomCombo
{
    private const float PathBuffRefreshThreshold = 15f;

    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.ViperAoeSingleKeyCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID != VPR.SteelMaw && actionID != VPR.ReavingMaw)
            return actionID;

        // —— ① 再醒：与单体共用世代→遗产顺序 ——
        if (HasEffect(VPR.Buffs.Reawakened))
            return InvokeReawakenSequence(lastComboMove, level);

        // —— ② 蛇尾追击：最后一击 ——
        if (OriginalHook(VPR.SerpentsTail) == VPR.LastLash && CanUseAction(VPR.LastLash))
            return VPR.LastLash;

        // —— ③ 连招中途 ——
        if (comboTime > 0)
        {
            // 钢口线：钢口 → 猎人咬 → 锯齿口
            if (lastComboMove == VPR.SteelMaw && level >= VPR.Levels.HuntersBite)
                return VPR.HuntersBite;

            if (lastComboMove == VPR.HuntersBite && level >= VPR.Levels.AoE3rdCombo)
                return VPR.JaggedMaw;

            // 夺口线：夺口 → 迅皮咬 → 血口
            if (lastComboMove == VPR.ReavingMaw && level >= VPR.Levels.SwiftskinsBite)
                return VPR.SwiftskinsBite;

            if (lastComboMove == VPR.SwiftskinsBite && level >= VPR.Levels.AoE3rdCombo)
                return VPR.BloodiedMaw;
        }

        // —— ④ 起手/断连：选线（与单体同一套磨钢/磨夺逻辑）——
        return OriginalHook(SelectStarterPath(level));
    }

    private static uint InvokeReawakenSequence(uint lastComboMove, byte level)
    {
        if (level >= VPR.Levels.Legacies)
        {
            var tail = OriginalHook(VPR.SerpentsTail);
            if (tail is VPR.FirstLegacy or VPR.SecondLegacy or VPR.ThirdLegacy or VPR.FourthLegacy)
                return tail;
        }

        if (lastComboMove is VPR.FirstGeneration or VPR.FirstLegacy)
            return VPR.SecondGeneration;

        if (lastComboMove is VPR.SecondGeneration or VPR.SecondLegacy)
            return VPR.ThirdGeneration;

        if (lastComboMove is VPR.ThirdGeneration or VPR.ThirdLegacy)
            return VPR.FourthGeneration;

        if (lastComboMove is VPR.FourthGeneration or VPR.FourthLegacy)
            return level >= VPR.Levels.Ouroboros ? VPR.Ouroboros : VPR.FirstGeneration;

        return VPR.FirstGeneration;
    }

    private static uint SelectStarterPath(byte level)
    {
        // AoE 夺口与夺牙同级解锁（35 vs 10），低级只走钢口
        if (level < VPR.Levels.ReavingMaw)
            return VPR.SteelMaw;

        var honedSteel = FindEffect(VPR.Buffs.HonedSteel);
        var honedReavers = FindEffect(VPR.Buffs.HonedReavers);

        var steelUrgent = honedSteel is not null && honedSteel.RemainingTime < PathBuffRefreshThreshold;
        var reavingUrgent = honedReavers is not null && honedReavers.RemainingTime < PathBuffRefreshThreshold;

        if (steelUrgent && !reavingUrgent)
            return VPR.SteelMaw;

        if (reavingUrgent && !steelUrgent)
            return VPR.ReavingMaw;

        if (honedSteel is not null && honedReavers is not null)
            return honedSteel.RemainingTime <= honedReavers.RemainingTime
                ? VPR.SteelMaw
                : VPR.ReavingMaw;

        if (honedSteel is not null)
            return VPR.SteelMaw;

        if (honedReavers is not null)
            return VPR.ReavingMaw;

        return VPR.SteelMaw;
    }
}