using System;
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
// 【连招逻辑区】VPR 仅保留单体 / AoE 一键
//
// 一键优先级（单体 / AoE 同构）：
//   1. 再醒中 → 世代→遗产（静态步骤推进；lastComboMove 不记录世代）
//   2. 蛇尾追击就绪 → 死亡响尾 / 最后一击
//   3. 连招中途 → 按 lastComboMove 推进；三段优先信游戏 OriginalHook
//   4. 断连/起手 → 按量谱高亮（磨钢=左/钢牙，磨夺=右/夺牙）选线
//
// 实测配对（关一键后游戏显示为准）：
//   钢牙 → 猎人刺 → 侧面破牙(侧) / 后破牙(背)
//   夺牙 → 迅皮刺 → 侧面刺击(侧) / 后刺击(背)
// ============================================================================

/// <summary>再醒世代进度（ST/AoE 共用；游戏 lastComboMove 不记录世代）。</summary>
internal static class VprReawakenProgress
{
    private static bool active;
    private static int step; // 0=一世代 … 3=四世代 4=衔尾蛇
    private static uint lastShown;

    public static void Reset() => (active, step, lastShown) = (false, 0, 0);

    /// <summary>
    /// 返回再醒期间一键应显示的技能。
    /// 遗产就绪优先显示遗产；遗产消失视为已消费，推进到下一段世代。
    /// </summary>
    public static uint Next(uint fallbackActionId, byte level, Func<uint> originalHook, Func<bool> legacyReady)
    {
        if (!active)
        {
            active = true;
            step = 0;
            lastShown = 0;
        }

        // 遗产优先（蛇尾 hook）
        if (level >= VPR.Levels.Legacies && legacyReady())
        {
            var tail = originalHook();
            if (tail is VPR.FirstLegacy or VPR.SecondLegacy or VPR.ThirdLegacy or VPR.FourthLegacy)
            {
                lastShown = tail;
                return tail;
            }
        }

        // 上一帧在放遗产、这一帧遗产没了 → 已消费，世代 +1
        if (lastShown is VPR.FirstLegacy or VPR.SecondLegacy or VPR.ThirdLegacy or VPR.FourthLegacy)
        {
            step++;
            lastShown = 0;
        }

        var gen = step switch
        {
            0 => VPR.FirstGeneration,
            1 => VPR.SecondGeneration,
            2 => VPR.ThirdGeneration,
            3 => VPR.FourthGeneration,
            _ => level >= VPR.Levels.Ouroboros ? VPR.Ouroboros : VPR.FirstGeneration,
        };

        // 衔尾蛇打完或再醒结束由调用方在 !Reawakened 时 Reset
        lastShown = gen;
        return gen;
    }
}

internal class ViperSingleKeyCombo : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.ViperSingleKeyCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID != VPR.SteelFangs && actionID != VPR.ReavingFangs)
            return actionID;

        // —— ① 再醒 ——
        if (HasEffect(VPR.Buffs.Reawakened))
        {
            return VprReawakenProgress.Next(
                actionID,
                level,
                () => OriginalHook(VPR.SerpentsTail),
                () =>
                {
                    var t = OriginalHook(VPR.SerpentsTail);
                    return t is VPR.FirstLegacy or VPR.SecondLegacy or VPR.ThirdLegacy or VPR.FourthLegacy;
                });
        }

        VprReawakenProgress.Reset();

        // —— ② 蛇尾追击：死亡响尾 ——
        if (OriginalHook(VPR.SerpentsTail) == VPR.DeathRattle && CanUseAction(VPR.DeathRattle))
            return VPR.DeathRattle;

        // —— ③ 连招中途 ——
        if (comboTime > 0)
        {
            // 钢牙 → 猎人刺
            if (lastComboMove == VPR.SteelFangs && level >= VPR.Levels.HuntersSting)
                return OriginalHook(VPR.SteelFangs);

            // 猎人刺 → 三段（破牙线：侧=侧面破牙，背=后破牙）
            if (lastComboMove == VPR.HuntersSting && level >= VPR.Levels.Single3rdCombo)
            {
                var hooked = OriginalHook(VPR.SteelFangs);
                var skill = hooked is VPR.FlanksbaneFang or VPR.HindsbaneFang
                    ? hooked
                    : GetRelativePosition() == RelativePosition.Rear ? VPR.HindsbaneFang : VPR.FlanksbaneFang;
                return WithPositionalHint(skill, PositionalType.FlankOrRear);
            }

            // 夺牙 → 迅皮刺
            if (lastComboMove == VPR.ReavingFangs && level >= VPR.Levels.SwiftskinsSting)
                return OriginalHook(VPR.ReavingFangs);

            // 迅皮刺 → 三段（刺线：侧=侧面刺击，背=后刺击；实测关一键后为后刺击）
            if (lastComboMove == VPR.SwiftskinsSting && level >= VPR.Levels.Single3rdCombo)
            {
                var hooked = OriginalHook(VPR.ReavingFangs);
                var skill = hooked is VPR.FlankstingStrike or VPR.HindstingStrike
                    ? hooked
                    : GetRelativePosition() == RelativePosition.Rear ? VPR.HindstingStrike : VPR.FlankstingStrike;
                return WithPositionalHint(skill, PositionalType.FlankOrRear);
            }
        }

        // —— ④ 起手/断连：量谱高亮（磨钢→钢牙，磨夺→夺牙）——
        return OriginalHook(SelectStarterPath(level));
    }

    /// <summary>
    /// 跟量谱高亮选线：左亮（磨钢）→ 钢牙；右亮（磨夺）→ 夺牙；都亮取剩余更短。
    /// </summary>
    private static uint SelectStarterPath(byte level)
    {
        if (level < VPR.Levels.ReavingFangs)
            return VPR.SteelFangs;

        var steel = FindEffect(VPR.Buffs.HonedSteel);
        var reavers = FindEffect(VPR.Buffs.HonedReavers);

        if (steel is not null && reavers is null)
            return VPR.SteelFangs;

        if (reavers is not null && steel is null)
            return VPR.ReavingFangs;

        if (steel is not null && reavers is not null)
            return steel.RemainingTime <= reavers.RemainingTime
                ? VPR.SteelFangs
                : VPR.ReavingFangs;

        return VPR.SteelFangs;
    }
}

internal class ViperAoeSingleKeyCombo : CustomCombo
{
    protected internal override CustomComboPreset Preset { get; } = CustomComboPreset.ViperAoeSingleKeyCombo;

    protected override ComboAction Invoke(uint actionID, uint lastComboMove, float comboTime, byte level)
    {
        if (actionID != VPR.SteelMaw && actionID != VPR.ReavingMaw)
            return actionID;

        // —— ① 再醒（与单体共用进度）——
        if (HasEffect(VPR.Buffs.Reawakened))
        {
            return VprReawakenProgress.Next(
                actionID,
                level,
                () => OriginalHook(VPR.SerpentsTail),
                () =>
                {
                    var t = OriginalHook(VPR.SerpentsTail);
                    return t is VPR.FirstLegacy or VPR.SecondLegacy or VPR.ThirdLegacy or VPR.FourthLegacy;
                });
        }

        VprReawakenProgress.Reset();

        // —— ② 蛇尾追击：最后一击 ——
        if (OriginalHook(VPR.SerpentsTail) == VPR.LastLash && CanUseAction(VPR.LastLash))
            return VPR.LastLash;

        // —— ③ 连招中途 ——
        if (comboTime > 0)
        {
            if (lastComboMove == VPR.SteelMaw && level >= VPR.Levels.HuntersBite)
                return OriginalHook(VPR.SteelMaw);

            if (lastComboMove == VPR.HuntersBite && level >= VPR.Levels.AoE3rdCombo)
                return OriginalHook(VPR.SteelMaw);

            if (lastComboMove == VPR.ReavingMaw && level >= VPR.Levels.SwiftskinsBite)
                return OriginalHook(VPR.ReavingMaw);

            if (lastComboMove == VPR.SwiftskinsBite && level >= VPR.Levels.AoE3rdCombo)
                return OriginalHook(VPR.ReavingMaw);
        }

        // —— ④ 起手/断连 ——
        return OriginalHook(SelectStarterPath(level));
    }

    private static uint SelectStarterPath(byte level)
    {
        if (level < VPR.Levels.ReavingMaw)
            return VPR.SteelMaw;

        var steel = FindEffect(VPR.Buffs.HonedSteel);
        var reavers = FindEffect(VPR.Buffs.HonedReavers);

        if (steel is not null && reavers is null)
            return VPR.SteelMaw;

        if (reavers is not null && steel is null)
            return VPR.ReavingMaw;

        if (steel is not null && reavers is not null)
            return steel.RemainingTime <= reavers.RemainingTime
                ? VPR.SteelMaw
                : VPR.ReavingMaw;

        return VPR.SteelMaw;
    }
}