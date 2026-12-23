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
    /// 固定能力：境符「二次元与三次元的境界」
    /// 选择倒计时栏中 1 个我方技能，反转其表/里界状态并触发 1 次【越界】。
    /// 每回合限用 2 次（B2 提升至 3 次）。
    /// </summary>
    public class S_YakumoYukari_P : Skill_Extended
    {
        public override bool Terms()
        {
            return BoundaryManager.TurnFixedUses < BoundaryManager.GetMaxFixedUsesPerTurn()
                && BoundaryManager.GetAllAllyCastSkills().Count > 0;
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            List<CastingSkill> allyCasts = BoundaryManager.GetAllAllyCastSkills();
            if (allyCasts.Count == 0)
            {
                return;
            }
            BoundaryManager.TurnFixedUses++;

            List<Skill> choices = new List<Skill>();
            foreach (CastingSkill cs in allyCasts)
            {
                Skill clone = cs.skill.CloneSkill(true, null, null, false);
                choices.Add(clone);
            }

            BattleSystem.instance.EffectDelays.Enqueue(
                BattleSystem.I_OtherSkillSelect(
                    choices,
                    new SkillButton.SkillClickDel(OnSelectCastSkill),
                    ScriptLocalization.System_SkillSelect.EffectSelect,
                    false, true, true, false, true));

            // 若本回合尚有剩余次数，在本次释放结算后重新解锁八云紫固定能力按钮
            if (BoundaryManager.TurnFixedUses < BoundaryManager.GetMaxFixedUsesPerTurn())
            {
                BattleSystem.DelayInputAfter(CoReenableBasicSkill(this.BChar));
            }
        }

        private void OnSelectCastSkill(SkillButton btn)
        {
            if (btn == null || btn.Myskill == null)
            {
                return;
            }
            CastingSkill targetCast = BoundaryManager.FindAllyCastBySkill(btn.Myskill);
            if (targetCast != null)
            {
                BoundaryManager.ToggleInner(targetCast, this.BChar);
            }
        }

        private static IEnumerator CoReenableBasicSkill(BattleChar yukari)
        {
            yield return null;
            BattleAlly ally = yukari as BattleAlly;
            if (ally != null && !ally.IsDead && ally.MyBasicSkill != null)
            {
                ally.MyBasicSkill.InActive = false;
                ally.MyBasicSkill.ThisSkillUse = false;
            }
        }

        public override string DescExtended(string desc)
        {
            int maxUse = BoundaryManager.GetMaxFixedUsesPerTurn();
            int left = Math.Max(0, maxUse - BoundaryManager.TurnFixedUses);
            return base.DescExtended(desc)
                .Replace("&a", maxUse.ToString())
                .Replace("&b", left.ToString());
        }
    }

    /// <summary>
    /// 境符「四重结界」（初始）：1费 倒计时3 全体友军
    /// 倒计时期间全队防+10%；越界时护盾量+35%；结算赋予全体护盾。
    /// C4：护盾倍率额外+40%，额外赋予 2 种独立结界增益并延长友军已有增益 1 回合。
    /// </summary>
    public class S_YakumoYukari_0 : Skill_Extended, IP_SkillCastingStart, IP_SkillCastingQuit, IYukariCrossObserver
    {
        private int _crossBoostCount;

        public override void Init()
        {
            base.Init();
            this.CountingExtedned = true;
        }

        public void SkillCasting(CastingSkill ThisSkill)
        {
            _crossBoostCount = 0;
            if (BattleSystem.instance != null && BattleSystem.instance.AllyList != null)
            {
                foreach (BattleChar ally in BattleSystem.instance.AllyList)
                {
                    if (ally != null && !ally.IsDead)
                    {
                        ally.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_FourBarrier, this.BChar, false, 0, false, -1, false);
                    }
                }
            }
        }

        public void SkillCastingQuit(CastingSkill ThisSkill)
        {
            if (BattleSystem.instance != null && BattleSystem.instance.AllyList != null)
            {
                foreach (BattleChar ally in BattleSystem.instance.AllyList)
                {
                    if (ally != null)
                    {
                        ally.BuffRemove(ModItemKeys.Buff_B_YakumoYukari_FourBarrier, false);
                    }
                }
            }
        }

        public void OnBoundaryCross(CastingSkill crossedSkill, bool enteredInner, BattleChar yukari)
        {
            if (crossedSkill != null && crossedSkill.skill == this.MySkill)
            {
                _crossBoostCount++;
            }
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            int shield = ComputeShield();
            foreach (BattleChar target in Targets)
            {
                if (target != null && !target.IsDead)
                {
                    BoundaryManager.AddBarrier(target, this.BChar, shield);
                    if (YukariTalentTree.Has("C4"))
                    {
                        BoundaryManager.GrantMissingWards(target, this.BChar, 2, true);
                        BoundaryManager.ExtendAllPositiveBuffs(target, 1);
                    }
                }
            }
        }

        private int ComputeShield()
        {
            if (this.BChar == null)
            {
                return 0;
            }
            float baseStat = Math.Max(this.BChar.GetStat.reg, this.BChar.GetStat.atk);
            float pct = 0.70f + _crossBoostCount * 0.35f;
            if (YukariTalentTree.Has("C4"))
            {
                pct += 0.40f;
            }
            pct *= (1f + BoundaryManager.GetInnerStayBonusPercent(this.MySkill) * 0.01f);
            return Mathf.Max(2, Mathf.RoundToInt(baseStat * pct));
        }

        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", ComputeShield().ToString());
        }
    }

    /// <summary>
    /// 幻巢「飞光虫之巢」：2费 倒计时2 单体敌 无视嘲讽
    /// 150% 伤害；越界时伤害+40%并追加 1 次 60% 随机弹幕。
    /// B5：越界后必暴且额外追加 1 次随机弹幕（合计 2 发）。
    /// </summary>
    public class S_YakumoYukari_1 : Skill_Extended, IYukariCrossObserver
    {
        private bool _crossed;

        public override void Init()
        {
            base.Init();
            this.CountingExtedned = true;
        }

        public void OnBoundaryCross(CastingSkill crossedSkill, bool enteredInner, BattleChar yukari)
        {
            if (crossedSkill != null && crossedSkill.skill == this.MySkill)
            {
                _crossed = true;
                this.PlusSkillPerStat.Damage = 40;
                if (YukariTalentTree.Has("B5"))
                {
                    this.PlusSkillStat.cri = 100f;
                }
            }
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (_crossed)
            {
                int shots = YukariTalentTree.Has("B5") ? 2 : 1;
                for (int i = 0; i < shots; i++)
                {
                    BoundaryManager.FireRandomGapShot(this.BChar, 60);
                }
            }
        }
    }

    /// <summary>
    /// 结界「充满魅力的四重结界」：3费 倒计时4 全体友军
    /// 倒计时期间全队受伤 -20% 且八云紫获嘲讽；越界时全队获 1 独立结界增益；
    /// 结算赋予全队 120% 护盾与保护体力极限。C4 再强化 +40% 护盾与 +2 独立增益 + 延 1 回合。
    /// </summary>
    public class S_YakumoYukari_2 : Skill_Extended, IP_SkillCastingStart, IP_SkillCastingQuit, IYukariCrossObserver
    {
        public override void Init()
        {
            base.Init();
            this.CountingExtedned = true;
        }

        public void SkillCasting(CastingSkill ThisSkill)
        {
            if (this.BChar != null && !this.BChar.IsDead)
            {
                this.BChar.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Taunt, this.BChar, false, 0, false, -1, false);
            }
            if (BattleSystem.instance != null && BattleSystem.instance.AllyList != null)
            {
                foreach (BattleChar ally in BattleSystem.instance.AllyList)
                {
                    if (ally != null && !ally.IsDead)
                    {
                        ally.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Charm, this.BChar, false, 0, false, -1, false);
                    }
                }
            }
        }

        public void SkillCastingQuit(CastingSkill ThisSkill)
        {
            if (BattleSystem.instance != null && BattleSystem.instance.AllyList != null)
            {
                foreach (BattleChar ally in BattleSystem.instance.AllyList)
                {
                    if (ally != null)
                    {
                        ally.BuffRemove(ModItemKeys.Buff_B_YakumoYukari_Charm, false);
                    }
                }
            }
        }

        public void OnBoundaryCross(CastingSkill crossedSkill, bool enteredInner, BattleChar yukari)
        {
            if (crossedSkill != null && crossedSkill.skill == this.MySkill && BattleSystem.instance != null && BattleSystem.instance.AllyList != null)
            {
                foreach (BattleChar ally in BattleSystem.instance.AllyList)
                {
                    if (ally != null && !ally.IsDead)
                    {
                        BoundaryManager.GrantMissingWards(ally, this.BChar, 1, false);
                    }
                }
            }
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            int shield = ComputeShield();
            foreach (BattleChar target in Targets)
            {
                if (target != null && !target.IsDead)
                {
                    BoundaryManager.AddBarrier(target, this.BChar, shield);
                    target.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_LifeDeath_Mark, this.BChar, false, 0, false, -1, false);
                    if (YukariTalentTree.Has("C4"))
                    {
                        BoundaryManager.GrantMissingWards(target, this.BChar, 2, true);
                        BoundaryManager.ExtendAllPositiveBuffs(target, 1);
                    }
                }
            }
        }

        private int ComputeShield()
        {
            if (this.BChar == null)
            {
                return 0;
            }
            float baseStat = Math.Max(this.BChar.GetStat.reg, this.BChar.GetStat.atk);
            float pct = YukariTalentTree.Has("C4") ? 1.60f : 1.20f;
            pct *= (1f + BoundaryManager.GetInnerStayBonusPercent(this.MySkill) * 0.01f);
            return Mathf.Max(3, Mathf.RoundToInt(baseStat * pct));
        }

        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", ComputeShield().ToString());
        }
    }

    /// <summary>
    /// 结界「客观结界」：1费 迅速 倒计时3 无指向
    /// 倒计时期间我方倒计时技能威力 +20%（C5 额外全队攻击 +15%）；
    /// 越界时全队解除 1 个减益并赋予少量护盾（C5 额外回复体力）；结算抽 1 牌。
    /// </summary>
    public class S_YakumoYukari_3 : Skill_Extended, IP_SkillCastingStart, IP_SkillCastingQuit, IYukariCrossObserver
    {
        public override void Init()
        {
            base.Init();
            this.CountingExtedned = true;
        }

        public void SkillCasting(CastingSkill ThisSkill)
        {
            if (BattleSystem.instance != null && BattleSystem.instance.AllyList != null)
            {
                foreach (BattleChar ally in BattleSystem.instance.AllyList)
                {
                    if (ally != null && !ally.IsDead)
                    {
                        ally.BuffAdd(ModItemKeys.Buff_B_YakumoYukari_Objective, this.BChar, false, 0, false, -1, false);
                    }
                }
            }
        }

        public void SkillCastingQuit(CastingSkill ThisSkill)
        {
            if (BattleSystem.instance != null && BattleSystem.instance.AllyList != null)
            {
                foreach (BattleChar ally in BattleSystem.instance.AllyList)
                {
                    if (ally != null)
                    {
                        ally.BuffRemove(ModItemKeys.Buff_B_YakumoYukari_Objective, false);
                    }
                }
            }
        }

        public void OnBoundaryCross(CastingSkill crossedSkill, bool enteredInner, BattleChar yukari)
        {
            if (crossedSkill == null || crossedSkill.skill != this.MySkill || BattleSystem.instance == null)
            {
                return;
            }
            int shield = Mathf.Max(2, Mathf.RoundToInt(Math.Max(this.BChar.GetStat.reg, this.BChar.GetStat.atk) * 0.35f));
            int heal = Mathf.Max(2, Mathf.RoundToInt(this.BChar.GetStat.reg * 0.45f));
            foreach (BattleChar ally in BattleSystem.instance.AllyList)
            {
                if (ally == null || ally.IsDead)
                {
                    continue;
                }
                List<Buff> debuffs = ally.GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, true, false);
                if (debuffs != null && debuffs.Count > 0)
                {
                    debuffs[0].SelfDestroy();
                }
                BoundaryManager.AddBarrier(ally, this.BChar, shield);
                if (YukariTalentTree.Has("C5"))
                {
                    ally.Heal(this.BChar, heal, false, false, null);
                }
            }
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (BattleSystem.instance != null && BattleSystem.instance.AllyTeam != null)
            {
                BattleSystem.instance.AllyTeam.Draw(1);
            }
        }
    }

    /// <summary>
    /// 式神「八云蓝」：2费 倒计时5 无指向
    /// 处于倒计时栏（含里界）期间，每当其他我方倒计时技能结算或场上发生【越界】，
    /// 向随机敌人攻击 1 次（75% 攻击力，每回合上限 3 次，B4 上限 6 次）；
    /// 越界时手牌生成 1 张衍生技「式神『橙』」（每回合限 1 次）；B4 打出时立即生成 1 张「式神『橙』」。
    /// </summary>
    public class S_YakumoYukari_4 : Skill_Extended, IP_SkillCastingStart, IYukariCrossObserver, IYukariCastResolveObserver
    {
        public override void Init()
        {
            base.Init();
            this.CountingExtedned = true;
        }

        public void SkillCasting(CastingSkill ThisSkill)
        {
            // B4：打出「式神『八云蓝』」时立即在手牌生成 1 张「式神『橙』」
            if (YukariTalentTree.Has("B4") && BattleSystem.instance != null && BattleSystem.instance.AllyTeam != null)
            {
                CreateChenInHand(this.BChar);
            }
        }

        public void OnBoundaryCross(CastingSkill crossedSkill, bool enteredInner, BattleChar yukari)
        {
            if (crossedSkill != null && crossedSkill.skill == this.MySkill && !BoundaryManager.TurnLanGenChen)
            {
                BoundaryManager.TurnLanGenChen = true;
                CreateChenInHand(this.BChar);
            }
            TriggerLanStrike();
        }

        public void OnAllyCastSkillResolved(CastingSkill resolvedSkill, BattleChar yukari)
        {
            if (resolvedSkill != null && resolvedSkill.skill != this.MySkill)
            {
                TriggerLanStrike();
            }
        }

        private void TriggerLanStrike()
        {
            int maxHits = YukariTalentTree.Has("B4") ? 6 : 3;
            if (BoundaryManager.TurnLanHits >= maxHits || this.BChar == null || this.BChar.IsDead)
            {
                return;
            }
            BoundaryManager.TurnLanHits++;
            BoundaryManager.FireRandomGapShot(this.BChar, 75);

            // 同步触发场上在栏的「式神『橙』」全体连携攻击
            if (BattleSystem.instance != null && BattleSystem.instance.CastSkills != null)
            {
                foreach (CastingSkill cs in BattleSystem.instance.CastSkills.ToList())
                {
                    if (cs == null || cs.skill == null || cs.skill.AllExtendeds == null)
                    {
                        continue;
                    }
                    foreach (Skill_Extended ex in cs.skill.AllExtendeds)
                    {
                        S_YakumoYukari_4_Chen chen = ex as S_YakumoYukari_4_Chen;
                        if (chen != null)
                        {
                            chen.TriggerChenCombo();
                        }
                    }
                }
            }
        }

        public static void CreateChenInHand(BattleChar yukari)
        {
            if (yukari == null || BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null)
            {
                return;
            }
            Skill chen = Skill.TempSkill(ModItemKeys.Skill_S_YakumoYukari_4_Chen, yukari, yukari.MyTeam);
            chen.isExcept = true;
            BattleSystem.instance.AllyTeam.Add(chen, true);
        }

        public override string DescExtended(string desc)
        {
            int maxHits = YukariTalentTree.Has("B4") ? 6 : 3;
            int dmg = this.BChar != null ? Mathf.RoundToInt(this.BChar.GetStat.atk * 0.75f) : 0;
            return base.DescExtended(desc)
                .Replace("&a", dmg.ToString())
                .Replace("&b", maxHits.ToString());
        }
    }

    /// <summary>
    /// 衍生技：式神「橙」：0费 放逐 倒计时3 全体敌人
    /// 处于倒计时栏期间，每当「八云蓝」触发攻击或自身【越界】时，对全体敌人追加 1 次 40% 攻击力打击（B4 为 65%）。
    /// </summary>
    public class S_YakumoYukari_4_Chen : Skill_Extended, IYukariCrossObserver
    {
        public override void Init()
        {
            base.Init();
            this.CountingExtedned = true;
        }

        public void OnBoundaryCross(CastingSkill crossedSkill, bool enteredInner, BattleChar yukari)
        {
            if (crossedSkill != null && crossedSkill.skill == this.MySkill)
            {
                TriggerChenCombo();
            }
        }

        public void TriggerChenCombo()
        {
            if (this.BChar == null || this.BChar.IsDead)
            {
                return;
            }
            int pct = YukariTalentTree.Has("B4") ? 65 : 40;
            BoundaryManager.FireAoEGapWave(this.BChar, pct);
        }

        public override string DescExtended(string desc)
        {
            int pct = YukariTalentTree.Has("B4") ? 65 : 40;
            int dmg = this.BChar != null ? Mathf.RoundToInt(this.BChar.GetStat.atk * pct * 0.01f) : 0;
            return base.DescExtended(desc)
                .Replace("&a", dmg.ToString())
                .Replace("&b", pct.ToString());
        }
    }
}
