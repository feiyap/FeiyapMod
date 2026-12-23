using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

namespace YakumoYukari
{
    /// <summary>
    /// 境符「色与空的境界」：1费 迅速 倒计时选择
    /// 选择倒计时栏中至多 2 个我方技能反转其表/里界状态（触发越界），离开里界时使其倒计时 -2。
    /// A4：可选上限提升至 3 个，离开里界时额外倒计时 -1 且本回合首次额外抽 1 牌。
    /// </summary>
    public class S_YakumoYukari_5 : Skill_Extended
    {
        private int _remainingPicks;
        private readonly HashSet<int> _pickedSeeds = new HashSet<int>();

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            _pickedSeeds.Clear();
            _remainingPicks = YukariTalentTree.Has("A4") ? 3 : 2;
            EnqueueNextPick();
        }

        private void EnqueueNextPick()
        {
            if (_remainingPicks <= 0 || BattleSystem.instance == null)
            {
                return;
            }
            List<Skill> choices = new List<Skill>();
            foreach (CastingSkill cs in BoundaryManager.GetAllAllyCastSkills())
            {
                int seed = BoundaryManager.GetSkillSeed(cs);
                if (seed != 0 && _pickedSeeds.Contains(seed))
                {
                    continue;
                }
                choices.Add(cs.skill.CloneSkill(true, null, null, false));
            }
            if (choices.Count == 0)
            {
                return;
            }
            BattleSystem.instance.EffectDelays.Enqueue(
                BattleSystem.I_OtherSkillSelect(
                    choices,
                    new SkillButton.SkillClickDel(OnPick),
                    ScriptLocalization.System_SkillSelect.EffectSelect,
                    true, true, true, false, true));
        }

        private void OnPick(SkillButton btn)
        {
            if (btn == null || btn.Myskill == null)
            {
                return;
            }
            CastingSkill target = BoundaryManager.FindAllyCastBySkill(btn.Myskill);
            if (target != null)
            {
                int seed = BoundaryManager.GetSkillSeed(target);
                if (seed != 0)
                {
                    _pickedSeeds.Add(seed);
                }
                bool wasInner = BoundaryManager.IsInInner(target);
                BoundaryManager.ToggleInner(target, this.BChar);
                if (wasInner)
                {
                    int reduce = YukariTalentTree.Has("A4") ? 3 : 2;
                    BoundaryManager.ModifyCastCountdown(target, -reduce, true);
                    if (YukariTalentTree.Has("A4") && !BoundaryManager.TurnA4DrawUsed && BattleSystem.instance != null && BattleSystem.instance.AllyTeam != null)
                    {
                        BoundaryManager.TurnA4DrawUsed = true;
                        BattleSystem.instance.AllyTeam.Draw(1);
                    }
                }
            }
            _remainingPicks--;
            EnqueueNextPick();
        }

        public override string DescExtended(string desc)
        {
            int picks = YukariTalentTree.Has("A4") ? 3 : 2;
            int red = YukariTalentTree.Has("A4") ? 3 : 2;
            return base.DescExtended(desc)
                .Replace("&a", picks.ToString())
                .Replace("&b", red.ToString());
        }
    }

    /// <summary>
    /// 境符「波与粒的境界」：2费 倒计时3 全体敌人
    /// 基础 2 段 × 50% 全体伤害；越界时攻击段数 +1（上限 +3，B5 上限 +5 且每段倍率 +15%）；
    /// 结算时场上每有 2 个其他我方倒计时技能额外追加 1 段。
    /// </summary>
    public class S_YakumoYukari_6 : Skill_Extended, IYukariCrossObserver
    {
        private int _bonusHits;

        public override void Init()
        {
            base.Init();
            this.CountingExtedned = true;
        }

        public void OnBoundaryCross(CastingSkill crossedSkill, bool enteredInner, BattleChar yukari)
        {
            if (crossedSkill != null && crossedSkill.skill == this.MySkill)
            {
                int maxBonus = YukariTalentTree.Has("B5") ? 5 : 3;
                if (_bonusHits < maxBonus)
                {
                    _bonusHits++;
                }
            }
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            int pct = YukariTalentTree.Has("B5") ? 65 : 50;
            if (SkillD != null && SkillD.MySkill != null && SkillD.MySkill.Effect_Target != null)
            {
                SkillD.MySkill.Effect_Target.DMG_Per = pct;
            }
            // 本体已打出第 1 段，补充剩余段数（基础 2 段 + 越界段数 + 在栏队友倒计时每 2 个 +1 段）
            int extraByCast = BoundaryManager.GetOtherAllyCastCount(this.MySkill) / 2;
            int extraWaves = 1 + _bonusHits + extraByCast;
            for (int i = 0; i < extraWaves; i++)
            {
                BoundaryManager.FireAoEGapWave(this.BChar, pct);
            }
        }

        public override string DescExtended(string desc)
        {
            int pct = YukariTalentTree.Has("B5") ? 65 : 50;
            int totalHits = 2 + _bonusHits + BoundaryManager.GetOtherAllyCastCount(this.MySkill) / 2;
            int dmg = this.BChar != null ? Mathf.RoundToInt(this.BChar.GetStat.atk * pct * 0.01f) : 0;
            return base.DescExtended(desc)
                .Replace("&a", dmg.ToString())
                .Replace("&b", totalHits.ToString());
        }
    }

    /// <summary>
    /// 罔两「八云紫的神隐」：1费 迅速 倒计时3 任意单体
    /// 指友军：倒计时期间受伤 -50% 且保护体力极限，离开倒计时栏时回血并获 1 个独立结界增益；
    /// 指敌人：倒计时期间攻 -30%、受倒计时伤 +25%；越界时使敌人行动倒计时 +1（A5 改为直接锁定为 1）。
    /// </summary>
    public class S_YakumoYukari_7 : Skill_Extended, IP_SkillCastingStart, IP_SkillCastingQuit, IYukariCrossObserver
    {
        private BattleChar _castTarget;

        public override void Init()
        {
            base.Init();
            this.CountingExtedned = true;
        }

        public void SkillCasting(CastingSkill ThisSkill)
        {
            _castTarget = ThisSkill != null ? ThisSkill.Target : null;
            if (_castTarget == null || _castTarget.IsDead)
            {
                return;
            }
            if (_castTarget.Info.Ally)
            {
                _castTarget.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Hidden_Ally, this.BChar, false, 0, false, -1, false);
            }
            else
            {
                _castTarget.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Hidden_Enemy, this.BChar, false, 0, false, -1, false);
            }
        }

        public void SkillCastingQuit(CastingSkill ThisSkill)
        {
            BattleChar target = _castTarget ?? (ThisSkill != null ? ThisSkill.Target : null);
            if (target == null)
            {
                return;
            }
            if (target.Info.Ally)
            {
                target.BuffRemove(ModItemKeys.Buff_B_YakumoYukari_Hidden_Ally, false);
                if (!target.IsDead)
                {
                    int heal = Mathf.Max(3, Mathf.RoundToInt(this.BChar.GetStat.reg * 0.75f));
                    target.Heal(this.BChar, heal, false, false, null);
                    BoundaryManager.GrantMissingWards(target, this.BChar, 1, false);
                }
            }
            else
            {
                target.BuffRemove(ModItemKeys.Buff_B_YakumoYukari_Hidden_Enemy, false);
            }
            _castTarget = null;
        }

        public void OnBoundaryCross(CastingSkill crossedSkill, bool enteredInner, BattleChar yukari)
        {
            if (crossedSkill == null || crossedSkill.skill != this.MySkill || _castTarget == null || _castTarget.IsDead || _castTarget.Info.Ally)
            {
                return;
            }
            if (YukariTalentTree.Has("A5"))
            {
                BoundaryManager.LockEnemyActionAtOne(_castTarget, this.BChar);
            }
            else
            {
                BoundaryManager.DelayEnemyActions(_castTarget, 1);
            }
        }
    }

    /// <summary>
    /// 结界「动与静的均衡」：1费 迅速 抉择
    /// - 动之境界（指敌）：锁定目标最靠前行动倒计时为 1 至回合结束，并施加 1 回合「动之境界（受伤+30%）」；
    /// - 静之境界（指友）：赋予「静之境界（受伤-35%，2回合）」与护盾，并将倒计时栏 1 个我方技能放入里界。
    /// </summary>
    public class S_YakumoYukari_8 : Skill_Extended
    {
        public override void Init()
        {
            base.Init();
            this.ChoiceSkillList = new List<string>
            {
                ModItemKeys.Skill_S_YakumoYukari_8_Move,
                ModItemKeys.Skill_S_YakumoYukari_8_Still
            };
        }
    }

    public class S_YakumoYukari_8_Move : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            foreach (BattleChar target in Targets)
            {
                if (target != null && !target.IsDead && !target.Info.Ally)
                {
                    BoundaryManager.LockEnemyActionAtOne(target, this.BChar);
                    target.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Move, this.BChar, false, 0, false, -1, false);
                }
            }
        }
    }

    public class S_YakumoYukari_8_Still : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            int shield = Mathf.Max(3, Mathf.RoundToInt(Math.Max(this.BChar.GetStat.reg, this.BChar.GetStat.atk) * 0.70f));
            foreach (BattleChar target in Targets)
            {
                if (target != null && !target.IsDead && target.Info.Ally)
                {
                    target.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Still, this.BChar, false, 0, false, -1, false);
                    BoundaryManager.AddBarrier(target, this.BChar, shield);
                }
            }

            // 将倒计时栏中 1 个处于表界的我方技能放入里界
            List<CastingSkill> outerList = BoundaryManager.GetAllAllyCastSkills()
                .Where(c => !BoundaryManager.IsInInner(c))
                .ToList();
            if (outerList.Count == 1)
            {
                BoundaryManager.SetInner(outerList[0], true, this.BChar);
            }
            else if (outerList.Count > 1)
            {
                List<Skill> choices = outerList.Select(c => c.skill.CloneSkill(true, null, null, false)).ToList();
                BattleSystem.instance.EffectDelays.Enqueue(
                    BattleSystem.I_OtherSkillSelect(
                        choices,
                        new SkillButton.SkillClickDel(btn =>
                        {
                            CastingSkill c = BoundaryManager.FindAllyCastBySkill(btn != null ? btn.Myskill : null);
                            if (c != null)
                            {
                                BoundaryManager.SetInner(c, true, this.BChar);
                            }
                        }),
                        ScriptLocalization.System_SkillSelect.EffectSelect,
                        false, true, true, false, true));
            }
        }
    }

    /// <summary>
    /// 结界「光明与黑暗的网目」：1费 迅速 自身
    /// 抽 2 牌（优先倒计时技能），使手中 1 张倒计时技能费用 -1；
    /// 若存在【里界】技能，对全敌施加防御 -15%（C5 改为弱化+痛苦+干扰三类减益）并本回合额外 +1 等待次数。
    /// </summary>
    public class S_YakumoYukari_9 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null)
            {
                return;
            }
            // 优先从牌库抽取倒计时技能
            int drawn = 0;
            List<Skill> deckCounting = BattleSystem.instance.AllyTeam.Skills_Deck
                .Where(s => s != null && (s.Counting > 0 || (s.MySkill != null && s.MySkill.Counting > 0)))
                .ToList();
            foreach (Skill cs in deckCounting)
            {
                if (drawn >= 2)
                {
                    break;
                }
                BattleSystem.instance.AllyTeam.ForceDraw(cs);
                drawn++;
            }
            if (drawn < 2)
            {
                BattleSystem.instance.AllyTeam.Draw(2 - drawn);
            }

            // 使手牌中 1 个倒计时技能费用 -1
            Skill handCounting = BattleSystem.instance.AllyTeam.Skills
                .FirstOrDefault(s => s != null && s != SkillD && s.AP > 0 && (s.Counting > 0 || (s.MySkill != null && s.MySkill.Counting > 0)));
            if (handCounting != null)
            {
                handCounting.APChange -= 1;
            }

            if (BoundaryManager.GetInnerCount() > 0)
            {
                BattleSystem.instance.AllyTeam.WaitCount += 1;
                bool triad = YukariTalentTree.Has("C5");
                foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList.ToList())
                {
                    if (enemy == null || enemy.IsDead)
                    {
                        continue;
                    }
                    if (triad)
                    {
                        BoundaryManager.ApplyMissingDebuffTriad(enemy, this.BChar, true);
                    }
                    else
                    {
                        enemy.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Weak, this.BChar, false, 0, false, -1, false);
                    }
                }
            }
        }
    }

    /// <summary>
    /// 露西卡：捌器「将一切分成两个的东西」：0费 迅速 指向手牌技能
    /// 选择手中 1 个非稀有技能，生成 1 张附带放逐的复制并抽 1 牌；若存在【里界】技能，复制费用 -1。
    /// </summary>
    public class S_YakumoYukari_LucyD : Skill_Extended
    {
        public override bool SkillTargetSelectExcept(Skill ExceptSkill)
        {
            if (ExceptSkill == null || ExceptSkill.MySkill == null)
            {
                return true;
            }
            return ExceptSkill == this.MySkill || ExceptSkill.MySkill.Rare;
        }

        public override void SkillTargetSingle(List<Skill> Targets)
        {
            base.SkillTargetSingle(Targets);
            if (BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null)
            {
                return;
            }
            if (Targets != null && Targets.Count > 0 && Targets[0] != null)
            {
                Skill copy = Targets[0].CloneSkill(true, null, null, false);
                copy.isExcept = true;
                if (BoundaryManager.GetInnerCount() > 0 && copy.AP > 0)
                {
                    copy.APChange -= 1;
                }
                BattleSystem.instance.AllyTeam.Add(copy, true);
            }
            BattleSystem.instance.AllyTeam.Draw(1);
        }
    }

    /// <summary>
    /// 稀有卡：结界「生与死的境界」：2费 迅速 倒计时6 全体
    /// 倒计时期间所有友军体力不低于 1；每次【越界】赋予全体独立「生死界」增益与护盾；
    /// 离开倒计时栏时，按在栏期间累计越界次数对全体敌人造成伤害并恢复全体友军体力极限。
    /// </summary>
    public class S_YakumoYukari_Rare_1 : Skill_Extended, IP_SkillCastingStart, IP_SkillCastingQuit, IYukariCrossObserver
    {
        private int _castCrosses;

        public override void Init()
        {
            base.Init();
            this.CountingExtedned = true;
        }

        public void SkillCasting(CastingSkill ThisSkill)
        {
            _castCrosses = 0;
            if (BattleSystem.instance != null && BattleSystem.instance.AllyList != null)
            {
                foreach (BattleChar ally in BattleSystem.instance.AllyList)
                {
                    if (ally != null && !ally.IsDead)
                    {
                        ally.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_LifeDeath, this.BChar, false, 0, false, -1, false);
                    }
                }
            }
        }

        public void OnBoundaryCross(CastingSkill crossedSkill, bool enteredInner, BattleChar yukari)
        {
            _castCrosses++;
            if (BattleSystem.instance == null || BattleSystem.instance.AllyList == null)
            {
                return;
            }
            int shield = Mathf.Max(2, Mathf.RoundToInt(Math.Max(this.BChar.GetStat.reg, this.BChar.GetStat.atk) * 0.40f));
            foreach (BattleChar ally in BattleSystem.instance.AllyList)
            {
                if (ally != null && !ally.IsDead)
                {
                    ally.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_LifeDeath_Mark, this.BChar, false, 0, false, -1, false);
                    BoundaryManager.AddBarrier(ally, this.BChar, shield);
                }
            }
        }

        public void SkillCastingQuit(CastingSkill ThisSkill)
        {
            if (BattleSystem.instance == null)
            {
                return;
            }
            if (BattleSystem.instance.AllyList != null)
            {
                foreach (BattleChar ally in BattleSystem.instance.AllyList)
                {
                    if (ally == null)
                    {
                        continue;
                    }
                    ally.BuffRemove(ModItemKeys.Buff_B_YakumoYukari_LifeDeath, false);
                    if (!ally.IsDead)
                    {
                        ally.Recovery = ally.GetStat.maxhp;
                    }
                }
            }
            int pct = 80 + _castCrosses * 45;
            BoundaryManager.FireAoEGapWave(this.BChar, pct);
        }

        public override string DescExtended(string desc)
        {
            int pct = 80 + _castCrosses * 45;
            int dmg = this.BChar != null ? Mathf.RoundToInt(this.BChar.GetStat.atk * pct * 0.01f) : 0;
            return base.DescExtended(desc)
                .Replace("&a", dmg.ToString())
                .Replace("&b", _castCrosses.ToString());
        }
    }

    /// <summary>
    /// 稀有卡：废线「废弃车站下车之旅」：3费 迅速 倒计时8 全体敌人
    /// 处于倒计时栏（含里界）期间，场上每次发生【越界】或表界推进，自身倒计时 -1 并对全体敌人造成 70% 冲击伤害；
    /// 倒计时归 0 结算时造成 200% 无视防御全体列车核爆伤害。
    /// </summary>
    public class S_YakumoYukari_Rare_2 : Skill_Extended, IP_SkillCastingStart, IP_SkillUseHand_Team, IYukariCrossObserver
    {
        private CastingSkill _selfCast;

        public override void Init()
        {
            base.Init();
            this.CountingExtedned = true;
        }

        public void SkillCasting(CastingSkill ThisSkill)
        {
            _selfCast = ThisSkill;
        }

        public void OnBoundaryCross(CastingSkill crossedSkill, bool enteredInner, BattleChar yukari)
        {
            TriggerTrainShock(true);
        }

        public void SKillUseHand_Team(Skill skill)
        {
            if (skill == null || skill.NotCount || _selfCast == null)
            {
                return;
            }
            if (BattleSystem.instance != null && BattleSystem.instance.CastSkills.Contains(_selfCast) && !BoundaryManager.IsInInner(_selfCast))
            {
                TriggerTrainShock(false);
            }
        }

        private void TriggerTrainShock(bool reduceCountdown)
        {
            if (this.BChar == null || this.BChar.IsDead || _selfCast == null || BattleSystem.instance == null)
            {
                return;
            }
            if (!BattleSystem.instance.CastSkills.Contains(_selfCast))
            {
                return;
            }
            BoundaryManager.FireAoEGapWave(this.BChar, 70);
            if (reduceCountdown)
            {
                BoundaryManager.ModifyCastCountdown(_selfCast, -1, true);
            }
        }

        public override string DescExtended(string desc)
        {
            int shock = this.BChar != null ? Mathf.RoundToInt(this.BChar.GetStat.atk * 0.70f) : 0;
            return base.DescExtended(desc).Replace("&a", shock.ToString());
        }
    }

    /// <summary>
    /// 稀有卡：幻想「第一类永动机」：1费 迅速 一次性 自身
    /// 赋予永久增益「第一类永动机」：每累计发生 2 次越界或 2 次我方倒计时结算，对随机敌人造成 80% 轰击、叠加 1 层境界（每回合首次额外回 1 费）。
    /// </summary>
    public class S_YakumoYukari_Rare_3 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.BChar != null && !this.BChar.IsDead)
            {
                this.BChar.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Perpetual, this.BChar, false, 0, false, -1, false);
            }
        }
    }

    public class S_YakumoYukari_Token_Shot : Skill_Extended
    {
    }

    public class S_YakumoYukari_Token_AoE : Skill_Extended
    {
    }
}
