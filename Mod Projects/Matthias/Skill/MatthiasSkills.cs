using System.Collections;
using System.Collections.Generic;
using ChronoArkMod.Template;
using GameDataEditor;
using UnityEngine;

namespace Matthias
{
    /// <summary>
    /// 剑阶段变化时，把手牌、牌库、弃牌和固定技换成对应形态。
    /// </summary>
    public class MatthiasFormSkill : Skill_Extended
    {
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            MatthiasUtil.RequestSync(this.MySkill);
        }
    }

    /// <summary>
    /// 按目标烧伤、流血和自身烧伤追加伤害。
    /// </summary>
    public class MatthiasWoundSkill : MatthiasFormSkill
    {
        protected virtual float TargetRate
        {
            get { return 0.1f; }
        }

        protected virtual float SelfRate
        {
            get { return 0f; }
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            MatthiasAudio.PlayBelly();
            if (this.BChar == null || Targets == null || Targets.Count == 0)
            {
                return;
            }
            this.SkillBasePlus.Target_BaseDMG = MatthiasUtil.WoundDamage(this.BChar, Targets[0], this.TargetRate, this.SelfRate);
        }

        public override string DescExtended(string desc)
        {
            float atk = this.BChar != null ? this.BChar.GetStat.atk : 0f;
            return base.DescExtended(desc)
                .Replace("&a", ((int)(atk * this.TargetRate)).ToString())
                .Replace("&b", ((int)(atk * this.SelfRate)).ToString());
        }
    }

    /// <summary>
    /// 费用随纹身降低。打出后耗尽纹身并推进剑阶段。
    /// </summary>
    public class MatthiasDiscountSkill : Skill_Extended
    {
        protected virtual int BaseCost
        {
            get { return 0; }
        }

        protected virtual int NextStage
        {
            get { return -1; }
        }

        protected virtual bool GrantExecution
        {
            get { return false; }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            int stacks = MatthiasUtil.Stacks(this.BChar, ModItemKeys.Buff_B_Matthias_Tattoo);
            this.APChange = -Mathf.Min(this.BaseCost, stacks);
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.BChar == null || this.NextStage < 0)
            {
                return;
            }
            MatthiasUtil.ConsumeAll(this.BChar, ModItemKeys.Buff_B_Matthias_Tattoo);
            MatthiasUtil.EnterStage(this.BChar, this.NextStage, this.GrantExecution, this.MySkill);
        }
    }

    /// <summary>
    /// 仇怨重踏和即刻处刑重踏共用同一组连播台词。
    /// </summary>
    public class MatthiasCrushSkill : MatthiasFormSkill
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            MatthiasAudio.PlayCrush();
        }
    }

    /// <summary>
    /// 三个阶段的犯规：反击和主动打出使用不同台词。
    /// </summary>
    public class MatthiasFoulSkill : MatthiasFormSkill
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            MatthiasAudio.PlayFoul(SkillD);
        }
    }

    public class S_Matthias_0 : MatthiasFormSkill { }
    public class S_Matthias_0_1 : MatthiasCrushSkill { }
    public class S_Matthias_0_2 : MatthiasCrushSkill { }
    public class S_Matthias_1 : MatthiasFormSkill { }
    public class S_Matthias_1_1 : MatthiasFormSkill { }
    public class S_Matthias_1_2 : MatthiasFormSkill { }
    public class S_Matthias_2 : MatthiasFoulSkill { }
    public class S_Matthias_2_1 : MatthiasFoulSkill { }
    public class S_Matthias_2_2 : MatthiasFoulSkill { }
    public class S_Matthias_3 : MatthiasFormSkill { }

    /// <summary>
    /// 剖开你的肚子：目标每层烧伤和流血追加攻击力 10% 的伤害。
    /// </summary>
    public class S_Matthias_3_1 : MatthiasWoundSkill { }

    /// <summary>
    /// 穿腹：再按自身每层烧伤追加攻击力 25% 的伤害。
    /// </summary>
    public class S_Matthias_3_2 : MatthiasWoundSkill
    {
        protected override float SelfRate
        {
            get { return 0.25f; }
        }
    }

    /// <summary>
    /// 即刻处刑：濒死降费并波及体力最高的友军，自身每层烧伤追加打一次。
    /// </summary>
    public class S_Matthias_3_3 : MatthiasFormSkill
    {
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            bool dying = this.BChar != null && this.BChar.BuffFind(GDEItemKeys.Buff_B_Neardeath, false);
            this.APChange = dying ? -3 : 0;
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            MatthiasAudio.PlayExecute();
            if (this.BChar == null || Targets == null || Targets.Count == 0 || BattleSystem.instance == null)
            {
                return;
            }
            BattleChar enemy = Targets[0];
            this.SkillBasePlus.Target_BaseDMG = MatthiasUtil.WoundDamage(this.BChar, enemy, 0.1f, 0f);
            bool dying = this.BChar.BuffFind(GDEItemKeys.Buff_B_Neardeath, false);
            BattleChar ally = dying ? MatthiasUtil.HighestOtherAlly(this.BChar) : null;
            int burns = MatthiasUtil.Stacks(this.BChar, FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Burn);
            BattleSystem.DelayInputAfter(this.FollowUp(enemy, ally, burns));
        }

        public override string DescExtended(string desc)
        {
            float atk = this.BChar != null ? this.BChar.GetStat.atk : 0f;
            return base.DescExtended(desc).Replace("&a", ((int)(atk * 0.1f)).ToString());
        }

        private IEnumerator FollowUp(BattleChar enemy, BattleChar ally, int burns)
        {
            if (ally != null)
            {
                yield return this.Swing(ally);
                if (ally.IsDead && this.BChar != null && !this.BChar.IsDead)
                {
                    MatthiasUtil.AddStacks(this.BChar, this.BChar, ModItemKeys.Buff_B_Matthias_Tattoo, 4, 0);
                }
            }
            for (int i = 0; i < burns; i++)
            {
                if (enemy == null || enemy.IsDead || this.BChar == null || this.BChar.IsDead || BattleSystem.instance == null)
                {
                    yield break;
                }
                yield return this.Swing(enemy);
            }
        }

        private IEnumerator Swing(BattleChar target)
        {
            yield return new WaitForSecondsRealtime(0.2f);
            if (target == null || target.IsDead || this.BChar == null || this.BChar.IsDead || BattleSystem.instance == null)
            {
                yield break;
            }
            Skill skill = Skill.TempSkill(ModItemKeys.Skill_S_Matthias_Echo, this.BChar, this.BChar.MyTeam);
            if (skill == null)
            {
                yield break;
            }
            skill.PlusHit = true;
            skill.FreeUse = true;
            skill.NotCount = true;
            this.BChar.ParticleOut(skill, target);
            yield return null;
            while (BattleSystem.instance != null && (BattleSystem.instance.Particles.Count != 0 || GameObject.FindGameObjectsWithTag("EffectView").Length != 0))
            {
                yield return new WaitForSeconds(0.05f);
            }
        }
    }

    /// <summary>
    /// 追加处刑：只结算一次伤害，不再重复，也不再打友军。
    /// </summary>
    public class S_Matthias_Echo : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.BChar == null || Targets == null || Targets.Count == 0)
            {
                return;
            }
            this.SkillBasePlus.Target_BaseDMG = MatthiasUtil.WoundDamage(this.BChar, Targets[0], 0.1f, 0f);
        }
    }

    public class S_Matthias_Unwrap1 : MatthiasDiscountSkill
    {
        protected override int BaseCost { get { return 2; } }
        protected override int NextStage { get { return 1; } }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            MatthiasAudio.Play(MatthiasAudio.Unwrap1);
            base.SkillUseSingle(SkillD, Targets);
        }
    }

    public class S_Matthias_Unwrap2 : MatthiasDiscountSkill
    {
        protected override int BaseCost { get { return 3; } }
        protected override int NextStage { get { return 2; } }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            MatthiasAudio.Play(MatthiasAudio.Unwrap2);
            base.SkillUseSingle(SkillD, Targets);
        }
    }

    public class S_Matthias_Unwrap3 : MatthiasDiscountSkill
    {
        protected override int BaseCost { get { return 4; } }
        protected override int NextStage { get { return 3; } }
        protected override bool GrantExecution { get { return true; } }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            MatthiasAudio.Play(MatthiasAudio.Unwrap3);
            base.SkillUseSingle(SkillD, Targets);
        }
    }

    public class S_Matthias_4 : Skill_Extended { }

    /// <summary>
    /// 一点利他的牺牲不算什么：抽 2。烧伤由技能效果施加。
    /// </summary>
    public class S_Matthias_5 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (BattleSystem.instance != null && BattleSystem.instance.AllyTeam != null)
            {
                BattleSystem.instance.AllyTeam.Draw(2);
            }
        }
    }

    /// <summary>
    /// 看来都不用打开账簿了：已受伤的友军获得攻击力提升，自己获得 2 层纹身。
    /// </summary>
    public class S_Matthias_6 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.BChar == null || this.BChar.MyTeam == null || this.BChar.MyTeam.AliveChars == null)
            {
                return;
            }
            foreach (BattleChar ally in this.BChar.MyTeam.AliveChars)
            {
                if (ally == null || ally.IsDead || ally.HP >= ally.GetStat.maxhp)
                {
                    continue;
                }
                ally.BuffAdd(ModItemKeys.Buff_B_Matthias_Family, this.BChar, false, 0, false, -1, false);
            }
            MatthiasUtil.AddStacks(this.BChar, this.BChar, ModItemKeys.Buff_B_Matthias_Tattoo, 2, 0);
        }
    }

    public class S_Matthias_7 : Skill_Extended { }

    /// <summary>
    /// 仇怨纹身最大输出：耗尽纹身，直接进入莱瓦汀，并给自己 5 层必中烧伤。
    /// </summary>
    public class S_Matthias_Rare_0 : MatthiasDiscountSkill
    {
        protected override int BaseCost { get { return 4; } }
        protected override int NextStage { get { return 3; } }
        protected override bool GrantExecution { get { return true; } }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (this.BChar == null)
            {
                return;
            }
            MatthiasUtil.AddStacks(this.BChar, this.BChar, FeiyapLib.ModItemKeys.Buff_B_FeiyapLib_Burn, 5, 20);
        }
    }

    public class S_Matthias_Rare_1 : Skill_Extended { }

    /// <summary>
    /// 给你一朵小红花：抽 2。马蒂亚斯还活着就拆开一层包装。
    /// </summary>
    public class S_Matthias_LucyD : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            if (BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null)
            {
                return;
            }
            BattleSystem.instance.AllyTeam.Draw(2);
            if (BattleSystem.instance.AllyTeam.AliveChars == null)
            {
                return;
            }
            foreach (BattleChar ally in BattleSystem.instance.AllyTeam.AliveChars)
            {
                if (ally == null || ally.IsDead || ally.Info == null || ally.Info.KeyData != ModItemKeys.Character_Matthias)
                {
                    continue;
                }
                MatthiasUtil.UnwrapOnce(ally);
            }
        }
    }
}
