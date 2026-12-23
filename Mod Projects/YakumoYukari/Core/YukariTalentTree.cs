using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace YakumoYukari
{
    /// <summary>
    /// 八云紫局内持久化数据：保存境界点余额、已点亮天赋节点与防重复领取记录。
    /// 挂在 PlayData.TSavedata.CustomValues 上随周目存档序列化。
    /// </summary>
    [Serializable]
    public class CV_YakumoYukari : CustomValue
    {
        /// <summary>
        /// 本局累计获得的总境界点（开局初始 2 点）。
        /// </summary>
        public int TotalPoints = 2;

        /// <summary>
        /// 已点亮的天赋节点 ID 列表（默认包含 Root）。
        /// </summary>
        public List<string> UnlockedNodes = new List<string> { "Root" };

        /// <summary>
        /// 已领取过营地篝火境界点的关卡编号集合（防重刷）。
        /// </summary>
        public List<int> ClaimedCampStages = new List<int>();

        /// <summary>
        /// 已领取过推图推进境界点的关卡编号集合（防重刷）。
        /// </summary>
        public List<int> ClaimedAdvanceStages = new List<int>();

        /// <summary>
        /// 本场战斗是否已发放过胜利奖励（防重复触发）。
        /// </summary>
        public int BattleWinCount = 0;

        public void EnsureDefaults()
        {
            if (this.UnlockedNodes == null)
            {
                this.UnlockedNodes = new List<string>();
            }
            if (!this.UnlockedNodes.Contains("Root"))
            {
                this.UnlockedNodes.Insert(0, "Root");
            }
            if (this.ClaimedCampStages == null)
            {
                this.ClaimedCampStages = new List<int>();
            }
            if (this.ClaimedAdvanceStages == null)
            {
                this.ClaimedAdvanceStages = new List<int>();
            }
            if (this.TotalPoints < 2)
            {
                this.TotalPoints = 2;
            }
        }
    }

    public enum TalentBranch
    {
        Root,
        A,
        B,
        C
    }

    public enum TalentNodeType
    {
        Root,
        Small,
        SkillUpgrade,
        Ultimate
    }

    public class TalentNodeDef
    {
        public string Id;
        public TalentBranch Branch;
        public TalentNodeType Type;
        public int Cost;
        public float X;
        public float Y;
        public string ShortName;
        public string Title;
        public string IconChar;
        public string Cards;
        public bool AnyPrereq;
        public string[] Prereqs;
        public string[] DescLines;
    }

    /// <summary>
    /// 25 节点境界进化天赋树定义与读写操作。
    /// </summary>
    public static class YukariTalentTree
    {
        public static readonly List<TalentNodeDef> AllNodes = BuildNodes();
        public static readonly Dictionary<string, TalentNodeDef> NodeMap = AllNodes.ToDictionary(n => n.Id, n => n);

        private static List<TalentNodeDef> BuildNodes()
        {
            return new List<TalentNodeDef>
            {
                new TalentNodeDef
                {
                    Id = "Root", Branch = TalentBranch.Root, Type = TalentNodeType.Root, Cost = 0, X = 0.50f, Y = 0.095f,
                    ShortName = "境界的贤者", Title = "境界的贤者", IconChar = "隙", Cards = "", AnyPrereq = false, Prereqs = new string[0],
                    DescLines = new[]
                    {
                        "启用【表界 / 里界（冻结）】与【越界】体系。",
                        "我方倒计时技能被放入或拿出【里界】时触发【越界】：八云紫获得 1 层「境界」（攻击力 +1、我方倒计时技能伤害 +5%，基础上限 10 层）。",
                        "固定能力「境符『二次元与三次元的境界』」每回合可使用 2 次。"
                    }
                },
                // A 支线：倒计时专精
                new TalentNodeDef
                {
                    Id = "A1", Branch = TalentBranch.A, Type = TalentNodeType.Small, Cost = 1, X = 0.166f, Y = 0.245f,
                    ShortName = "隙间余韵", Title = "A1 · 隙间余韵", IconChar = "待", Cards = "", AnyPrereq = false, Prereqs = new[] { "Root" },
                    DescLines = new[]
                    {
                        "每场战斗开始时，队伍额外获得 +1 次「等待」次数。",
                        "八云紫战斗开始时初始「境界」层数 +1。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "A2", Branch = TalentBranch.A, Type = TalentNodeType.Small, Cost = 1, X = 0.092f, Y = 0.400f,
                    ShortName = "静滞蓄压", Title = "A2 · 静滞蓄压", IconChar = "静", Cards = "", AnyPrereq = false, Prereqs = new[] { "A1" },
                    DescLines = new[]
                    {
                        "处于【里界】的我方倒计时技能，每经历 1 个回合开始获得 +15% 结算伤害 / 治疗 / 护盾（最多叠加 3 层）。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "A3", Branch = TalentBranch.A, Type = TalentNodeType.Small, Cost = 1, X = 0.240f, Y = 0.400f,
                    ShortName = "须臾回流", Title = "A3 · 须臾回流", IconChar = "瞬", Cards = "", AnyPrereq = false, Prereqs = new[] { "A1" },
                    DescLines = new[]
                    {
                        "每回合首次触发【越界】后，本回合我方打出的下 1 张「迅速」技能恢复 1 点法力值。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "A4", Branch = TalentBranch.A, Type = TalentNodeType.SkillUpgrade, Cost = 2, X = 0.092f, Y = 0.570f,
                    ShortName = "色空流转", Title = "A4 · 色空流转", IconChar = "空", Cards = "境符「色与空的境界」", AnyPrereq = false, Prereqs = new[] { "A2" },
                    DescLines = new[]
                    {
                        "「境符『色与空的境界』」可选目标上限由 2 个提升至 3 个。",
                        "每次通过本技能使我方技能离开【里界】时，额外抽 1 牌（每回合限 1 次）并使其倒计时额外 -1。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "A5", Branch = TalentBranch.A, Type = TalentNodeType.SkillUpgrade, Cost = 2, X = 0.240f, Y = 0.570f,
                    ShortName = "动静定格", Title = "A5 · 动静定格", IconChar = "定", Cards = "结界「动与静的均衡」 & 罔两「八云紫的神隐」", AnyPrereq = false, Prereqs = new[] { "A3" },
                    DescLines = new[]
                    {
                        "「动之境界」附加的易伤对倒计时技能额外 +25%。",
                        "「罔两『八云紫的神隐』」指向敌人并触发【越界】时，将其最靠前行动倒计时直接拉齐至 1（本回合锁定不提前归 0 出手）。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "A6", Branch = TalentBranch.A, Type = TalentNodeType.Small, Cost = 1, X = 0.092f, Y = 0.735f,
                    ShortName = "隙间延时", Title = "A6 · 隙间延时", IconChar = "延", Cards = "", AnyPrereq = false, Prereqs = new[] { "A4" },
                    DescLines = new[]
                    {
                        "我方倒计时技能被放入【里界】时，自身倒计时额外 +1。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "A7", Branch = TalentBranch.A, Type = TalentNodeType.Small, Cost = 1, X = 0.240f, Y = 0.735f,
                    ShortName = "刹那焦点", Title = "A7 · 刹那焦点", IconChar = "焦", Cards = "", AnyPrereq = false, Prereqs = new[] { "A5" },
                    DescLines = new[]
                    {
                        "每回合首次将任意我方技能拿出【里界】时，使体力值最高的敌人最靠前行动倒计时变为 1 并锁定至回合结束不提前归 0。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "A8", Branch = TalentBranch.A, Type = TalentNodeType.Ultimate, Cost = 3, X = 0.166f, Y = 0.895f,
                    ShortName = "时序共鸣", Title = "A8 · 时序共鸣（终极）", IconChar = "时", Cards = "", AnyPrereq = true, Prereqs = new[] { "A6", "A7" },
                    DescLines = new[]
                    {
                        "每回合开始时，处于【里界】中倒计时最长的 1 个我方非稀有技能自动向外投影释放 1 次（50% 威力，不离开里界）。",
                        "每当任意我方倒计时技能结算时，使倒计时栏中另 1 个处于【表界】的我方技能倒计时 -1。"
                    }
                },
                // B 支线：强化自身专精
                new TalentNodeDef
                {
                    Id = "B1", Branch = TalentBranch.B, Type = TalentNodeType.Small, Cost = 1, X = 0.500f, Y = 0.245f,
                    ShortName = "贤者锋芒", Title = "B1 · 贤者锋芒", IconChar = "锋", Cards = "", AnyPrereq = false, Prereqs = new[] { "Root" },
                    DescLines = new[]
                    {
                        "八云紫基础攻击力 +2、暴击率 +8%。",
                        "「境界」层数上限由 10 层提升至 16 层。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "B2", Branch = TalentBranch.B, Type = TalentNodeType.Small, Cost = 1, X = 0.426f, Y = 0.400f,
                    ShortName = "境界深化", Title = "B2 · 境界深化", IconChar = "深", Cards = "", AnyPrereq = false, Prereqs = new[] { "B1" },
                    DescLines = new[]
                    {
                        "固定能力「境符『二次元与三次元的境界』」每回合使用次数 +1（变为 3 次）。",
                        "每层「境界」额外提供攻击力 +1（合计每层攻击力 +2）。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "B3", Branch = TalentBranch.B, Type = TalentNodeType.Small, Cost = 1, X = 0.574f, Y = 0.400f,
                    ShortName = "隙间穿甲", Title = "B3 · 隙间穿甲", IconChar = "破", Cards = "", AnyPrereq = false, Prereqs = new[] { "B1" },
                    DescLines = new[]
                    {
                        "八云紫的倒计时攻击技能结算时无视目标 25% 防御力。",
                        "每层「境界」额外提供暴击率 +3%。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "B4", Branch = TalentBranch.B, Type = TalentNodeType.SkillUpgrade, Cost = 2, X = 0.426f, Y = 0.570f,
                    ShortName = "式神觉醒", Title = "B4 · 式神觉醒·蓝与橙", IconChar = "狐", Cards = "式神「八云蓝」 & 式神「橙」", AnyPrereq = false, Prereqs = new[] { "B2" },
                    DescLines = new[]
                    {
                        "打出「式神『八云蓝』」时立即在手牌生成 1 张「式神『橙』」。",
                        "「八云蓝」每回合追击上限由 3 次提升至 6 次，「式神『橙』」全体连携伤害倍率提升至 65%。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "B5", Branch = TalentBranch.B, Type = TalentNodeType.SkillUpgrade, Cost = 2, X = 0.574f, Y = 0.570f,
                    ShortName = "虫巢波粒", Title = "B5 · 虫巢与波粒超载", IconChar = "弹", Cards = "幻巢「飞光虫之巢」 & 境符「波与粒的境界」", AnyPrereq = false, Prereqs = new[] { "B3" },
                    DescLines = new[]
                    {
                        "「幻巢『飞光虫之巢』」越界后必定暴击，并额外追加 1 次随机弹幕（合计 2 发追击）。",
                        "「境符『波与粒的境界』」越界加段上限由 +3 提升至 +5 段，每段额外 +15% 倍率。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "B6", Branch = TalentBranch.B, Type = TalentNodeType.Small, Cost = 1, X = 0.426f, Y = 0.735f,
                    ShortName = "越界弹幕", Title = "B6 · 越界弹幕", IconChar = "幕", Cards = "", AnyPrereq = false, Prereqs = new[] { "B4" },
                    DescLines = new[]
                    {
                        "每当场上触发 1 次【越界】，八云紫向随机敌人发射 1 枚无视嘲讽的隙间弹幕，造成攻击力 55% 的伤害。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "B7", Branch = TalentBranch.B, Type = TalentNodeType.Small, Cost = 1, X = 0.574f, Y = 0.735f,
                    ShortName = "境界超频", Title = "B7 · 境界超频", IconChar = "频", Cards = "", AnyPrereq = false, Prereqs = new[] { "B5" },
                    DescLines = new[]
                    {
                        "单张技能每回合【越界】触发上限由 2 次提升至 3 次。",
                        "八云紫暴击伤害 +30%。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "B8", Branch = TalentBranch.B, Type = TalentNodeType.Ultimate, Cost = 3, X = 0.500f, Y = 0.895f,
                    ShortName = "动静倾覆", Title = "B8 · 动静倾覆（终极）", IconChar = "倾", Cards = "", AnyPrereq = true, Prereqs = new[] { "B6", "B7" },
                    DescLines = new[]
                    {
                        "八云紫自己的攻击技能从【里界 → 表界】拿出时立即倒计时 -1（归 0 直接释放），本次释放伤害额外提升「境界层数 × 8%」。",
                        "持有 ≥10 层「境界」时，八云紫所有攻击与越界弹幕必定暴击。"
                    }
                },
                // C 支线：辅助增益专精（博丽灵梦搭档 + 坦克位）
                new TalentNodeDef
                {
                    Id = "C1", Branch = TalentBranch.C, Type = TalentNodeType.Small, Cost = 1, X = 0.834f, Y = 0.245f,
                    ShortName = "妖怪之躯", Title = "C1 · 妖怪之躯", IconChar = "躯", Cards = "", AnyPrereq = false, Prereqs = new[] { "Root" },
                    DescLines = new[]
                    {
                        "战斗开始时，八云紫获得最大体力 +20%、防御力 +12%、受疗量 +15%，确立前排承伤身板。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "C2", Branch = TalentBranch.C, Type = TalentNodeType.Small, Cost = 1, X = 0.760f, Y = 0.400f,
                    ShortName = "隙间嘲讽", Title = "C2 · 隙间嘲讽", IconChar = "盾", Cards = "", AnyPrereq = false, Prereqs = new[] { "C1" },
                    DescLines = new[]
                    {
                        "场上触发【越界】时，八云紫获得「嘲讽防护」（嘲讽敌方、受伤 -15%，持续 2 回合）与个人护盾。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "C3", Branch = TalentBranch.C, Type = TalentNodeType.Small, Cost = 1, X = 0.908f, Y = 0.400f,
                    ShortName = "结界恩赐", Title = "C3 · 结界恩赐", IconChar = "恩", Cards = "", AnyPrereq = false, Prereqs = new[] { "C1" },
                    DescLines = new[]
                    {
                        "场上触发【越界】时，依次为全体友军赋予 3 种不同名称的独立结界增益（表之护 防+5% / 里之护 闪避+5% / 隙之护 攻+5%，持续 3 回合）。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "C4", Branch = TalentBranch.C, Type = TalentNodeType.SkillUpgrade, Cost = 2, X = 0.760f, Y = 0.570f,
                    ShortName = "多重结界", Title = "C4 · 多重四重结界", IconChar = "重", Cards = "境符「四重结界」 & 结界「充满魅力的四重结界」", AnyPrereq = false, Prereqs = new[] { "C2" },
                    DescLines = new[]
                    {
                        "这两张技能的护盾倍率额外 +40%。",
                        "释放时额外为全体友军赋予 2 种尚未持有的独立结界增益（梦现加护 暴击+8% / 灵力同调 命中+8%），并使所有友军已有增益持续时间 +1 回合。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "C5", Branch = TalentBranch.C, Type = TalentNodeType.SkillUpgrade, Cost = 2, X = 0.908f, Y = 0.570f,
                    ShortName = "客观网目", Title = "C5 · 客观净界与网目", IconChar = "网", Cards = "结界「客观结界」 & 结界「光明与黑暗的网目」", AnyPrereq = false, Prereqs = new[] { "C3" },
                    DescLines = new[]
                    {
                        "「客观结界」在倒计时栏期间额外使全队攻击力 +15%，且每次越界为全队回复体力。",
                        "「光明与黑暗的网目」在存在【里界】技能时，对全体敌人一次性施加弱化 + 痛苦 + 干扰三类减益。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "C6", Branch = TalentBranch.C, Type = TalentNodeType.Small, Cost = 1, X = 0.760f, Y = 0.735f,
                    ShortName = "替身隙间", Title = "C6 · 替身隙间", IconChar = "替", Cards = "", AnyPrereq = false, Prereqs = new[] { "C4" },
                    DescLines = new[]
                    {
                        "当其他友军受到攻击时，非濒死的八云紫替其分担 35% 伤害，并将分担伤害的 50% 转化为全体保护罩。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "C7", Branch = TalentBranch.C, Type = TalentNodeType.Small, Cost = 1, X = 0.908f, Y = 0.735f,
                    ShortName = "结界侵蚀", Title = "C7 · 结界侵蚀", IconChar = "蚀", Cards = "", AnyPrereq = false, Prereqs = new[] { "C5" },
                    DescLines = new[]
                    {
                        "回合开始时，倒计时栏中每有 1 个处于【里界】的我方技能，对全体敌人施加 1 种缺失的减益（依次覆盖弱化 / 痛苦 / 干扰）。"
                    }
                },
                new TalentNodeDef
                {
                    Id = "C8", Branch = TalentBranch.C, Type = TalentNodeType.Ultimate, Cost = 3, X = 0.834f, Y = 0.895f,
                    ShortName = "博丽大结界", Title = "C8 · 博丽大结界（终极）", IconChar = "结", Cards = "", AnyPrereq = true, Prereqs = new[] { "C6", "C7" },
                    DescLines = new[]
                    {
                        "回合开始时，若存在处于【里界】的我方技能，赋予全队「保护体力极限」与高额护盾，且每名友军每持有 1 种增益受伤 -3%（上限 30%）。",
                        "八云紫持盾受击时，使攻击者下次伤害 -25% 并使八云紫获得 1 层「境界」。"
                    }
                }
            };
        }

        public static bool HasYukariInParty()
        {
            if (PlayData.TSavedata == null || PlayData.TSavedata.Party == null)
            {
                return false;
            }
            return PlayData.TSavedata.Party.Any(c => c != null && c.KeyData == ModItemKeys.Character_YakumoYukari);
        }

        public static CV_YakumoYukari GetSave(bool createIfMissing = true)
        {
            if (PlayData.TSavedata == null)
            {
                return null;
            }
            CV_YakumoYukari cv = PlayData.TSavedata.GetCustomValue<CV_YakumoYukari>();
            if (cv == null && createIfMissing)
            {
                cv = new CV_YakumoYukari();
                PlayData.TSavedata.AddCustomValue(cv);
            }
            if (cv != null)
            {
                cv.EnsureDefaults();
            }
            return cv;
        }

        public static bool Has(string nodeId)
        {
            if (string.IsNullOrEmpty(nodeId))
            {
                return false;
            }
            if (nodeId == "Root")
            {
                return true;
            }
            CV_YakumoYukari cv = GetSave(false);
            return cv != null && cv.UnlockedNodes != null && cv.UnlockedNodes.Contains(nodeId);
        }

        public static int GetSpentPoints()
        {
            CV_YakumoYukari cv = GetSave(false);
            if (cv == null)
            {
                return 0;
            }
            int sum = 0;
            foreach (string id in cv.UnlockedNodes)
            {
                TalentNodeDef def;
                if (NodeMap.TryGetValue(id, out def))
                {
                    sum += def.Cost;
                }
            }
            return sum;
        }

        public static int GetRemainingPoints()
        {
            CV_YakumoYukari cv = GetSave(true);
            if (cv == null)
            {
                return 0;
            }
            return Math.Max(0, cv.TotalPoints - GetSpentPoints());
        }

        public static int GetBranchSpent(TalentBranch branch)
        {
            CV_YakumoYukari cv = GetSave(false);
            if (cv == null)
            {
                return 0;
            }
            int sum = 0;
            foreach (TalentNodeDef def in AllNodes)
            {
                if (def.Branch == branch && cv.UnlockedNodes.Contains(def.Id))
                {
                    sum += def.Cost;
                }
            }
            return sum;
        }

        public static bool IsPrereqMet(TalentNodeDef node)
        {
            if (node == null || node.Prereqs == null || node.Prereqs.Length == 0)
            {
                return true;
            }
            if (node.AnyPrereq)
            {
                return node.Prereqs.Any(Has);
            }
            return node.Prereqs.All(Has);
        }

        public static bool CanUnlock(string nodeId)
        {
            TalentNodeDef node;
            if (!NodeMap.TryGetValue(nodeId, out node))
            {
                return false;
            }
            if (Has(nodeId))
            {
                return false;
            }
            return IsPrereqMet(node) && GetRemainingPoints() >= node.Cost;
        }

        public static bool UnlockNode(string nodeId)
        {
            if (!CanUnlock(nodeId))
            {
                return false;
            }
            CV_YakumoYukari cv = GetSave(true);
            if (cv == null)
            {
                return false;
            }
            cv.UnlockedNodes.Add(nodeId);
            return true;
        }

        /// <summary>
        /// 判定当前是否处于营地篝火场景（仅在营地篝火处开放免费洗点）。
        /// </summary>
        public static bool IsAtCampfire()
        {
            if (BattleSystem.instance != null)
            {
                return false;
            }
            try
            {
                if (PlayData.TSavedata != null && !string.IsNullOrEmpty(PlayData.TSavedata.NowStageMapKey))
                {
                    if (PlayData.TSavedata.NowStageMapKey.IndexOf("Camp", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return true;
                    }
                }
                if (StageSystem.instance != null && StageSystem.instance.StageData != null && !string.IsNullOrEmpty(StageSystem.instance.StageData.Key))
                {
                    if (StageSystem.instance.StageData.Key.IndexOf("Camp", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return true;
                    }
                }
                if (UnityEngine.Object.FindObjectOfType<Camp>() != null || UnityEngine.Object.FindObjectOfType<CampUI>() != null)
                {
                    return true;
                }
            }
            catch
            {
            }
            return false;
        }

        public static bool ResetAtCampfire()
        {
            if (!IsAtCampfire())
            {
                return false;
            }
            CV_YakumoYukari cv = GetSave(true);
            if (cv == null || cv.UnlockedNodes.Count <= 1)
            {
                return false;
            }
            cv.UnlockedNodes.Clear();
            cv.UnlockedNodes.Add("Root");
            return true;
        }

        public static void GrantBattleWin(bool isBoss)
        {
            if (!HasYukariInParty())
            {
                return;
            }
            CV_YakumoYukari cv = GetSave(true);
            if (cv == null)
            {
                return;
            }
            cv.BattleWinCount++;
            cv.TotalPoints += isBoss ? 2 : 1;
        }

        public static void GrantCampfire()
        {
            if (!HasYukariInParty())
            {
                return;
            }
            CV_YakumoYukari cv = GetSave(true);
            if (cv == null || PlayData.TSavedata == null)
            {
                return;
            }
            int stage = PlayData.TSavedata.StageNum;
            if (!cv.ClaimedCampStages.Contains(stage))
            {
                cv.ClaimedCampStages.Add(stage);
                cv.TotalPoints += 1;
            }
        }

        public static void GrantStageAdvance(int stageNum)
        {
            if (!HasYukariInParty() || stageNum <= 0)
            {
                return;
            }
            CV_YakumoYukari cv = GetSave(true);
            if (cv == null)
            {
                return;
            }
            if (!cv.ClaimedAdvanceStages.Contains(stageNum))
            {
                cv.ClaimedAdvanceStages.Add(stageNum);
                // 第 1 关初始已送 2 点，从第 2 关及以后每次推进新关给 +1 点
                if (stageNum >= 2)
                {
                    cv.TotalPoints += 1;
                }
            }
        }
    }
}
