using System.Collections;
using System.Collections.Generic;
using ChronoArkMod.Template;
using UnityEngine;

namespace FeiyapDestination
{
    /// <summary>
    /// 枯山水：消耗全部真法力与剑圣心，多次打击并撕裂伤口。
    /// </summary>
    public class S_FeiyapDestination_P : Skill_Extended, IP_SkillUse_Target
    {
        private int _hits;
        private int _trueSpent;
        private int _kenshin;

        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);
            this._trueSpent = TrueAp.SpendAllTrue();
            TrueAp.OnTrueApConsumed(this._trueSpent);
            this._kenshin = SkillUtil.KenshinStacks(this.BChar);
            SkillUtil.ClearAllKenshin(this.BChar);
            this._hits = this._trueSpent + this._kenshin;
            if (this._hits < 1)
            {
                this._hits = 1;
            }
            if (Targets == null || Targets.Count == 0)
            {
                return;
            }
            BattleChar target = Targets[0];
            // 额外连击（首击由引擎释放）
            for (int i = 1; i < this._hits; i++)
            {
                BattleSystem.DelayInput(this.CoExtraHit(target));
            }
        }

        private IEnumerator CoExtraHit(BattleChar target)
        {
            yield return new WaitForSecondsRealtime(0.12f);
            if (target == null || target.IsDead || this.BChar == null || this.BChar.IsDead)
            {
                yield break;
            }
            Skill hit = Skill.TempSkill(ModItemKeys.Skill_S_FeiyapDestination_P, this.BChar, this.BChar.MyTeam);
            hit.PlusHit = true;
            hit.FreeUse = true;
            // 莲心加伤
            int lx = 0;
            if (this.BChar.BuffFind(ModItemKeys.Buff_B_FeiyapDestination_Lianxin, false))
            {
                Buff b = this.BChar.BuffReturn(ModItemKeys.Buff_B_FeiyapDestination_Lianxin, false);
                lx = b != null ? b.StackNum : 0;
            }
            if (lx > 0)
            {
                Skill_Extended ex = new Skill_Extended();
                ex.SkillBasePlus.Target_BaseDMG = SkillUtil.AtkPer(this.BChar, 0.1f * lx);
                hit.ExtendedAdd(ex);
            }
            this.BChar.ParticleOut(hit, target);
            SkillUtil.TearWounds(this.BChar, target);
            yield break;
        }

        public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
        {
            if (hit == null || SP == null || SP.SkillData == null || SP.SkillData.MySkill == null
                || SP.SkillData.MySkill.KeyID != ModItemKeys.Skill_S_FeiyapDestination_P)
            {
                return;
            }
            // 首击莲心加伤已通过 SkillBasePlus；额外撕裂
            if (!SP.SkillData.PlusHit)
            {
                int lx = 0;
                if (this.BChar.BuffFind(ModItemKeys.Buff_B_FeiyapDestination_Lianxin, false))
                {
                    Buff b = this.BChar.BuffReturn(ModItemKeys.Buff_B_FeiyapDestination_Lianxin, false);
                    lx = b != null ? b.StackNum : 0;
                }
                if (lx > 0)
                {
                    int extra = SkillUtil.AtkPer(this.BChar, 0.1f * lx);
                    if (extra > 0)
                    {
                        hit.Damage(this.BChar, extra, false, false, false, 0, false, false, false);
                    }
                }
                SkillUtil.TearWounds(this.BChar, hit);
            }
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            int lx = 0;
            if (this.BChar != null && this.BChar.BuffFind(ModItemKeys.Buff_B_FeiyapDestination_Lianxin, false))
            {
                Buff b = this.BChar.BuffReturn(ModItemKeys.Buff_B_FeiyapDestination_Lianxin, false);
                lx = b != null ? b.StackNum : 0;
            }
            this.SkillBasePlus.Target_BaseDMG = SkillUtil.AtkPer(this.BChar, 0.1f * lx);
        }

        public override string DescExtended(string desc)
        {
            int a = SkillUtil.AtkPer(this.BChar, 0.15f);
            int lx = 0;
            if (this.BChar != null && this.BChar.BuffFind(ModItemKeys.Buff_B_FeiyapDestination_Lianxin, false))
            {
                Buff b = this.BChar.BuffReturn(ModItemKeys.Buff_B_FeiyapDestination_Lianxin, false);
                lx = b != null ? b.StackNum : 0;
            }
            int bDmg = SkillUtil.AtkPer(this.BChar, 0.1f * lx);
            int trueAp = TrueAp.TrueAP;
            int ken = SkillUtil.KenshinStacks(this.BChar);
            int times = trueAp + ken;
            if (times < 1)
            {
                times = 1;
            }
            int perHit = a + bDmg;
            int total = perHit * times;
            return base.DescExtended(desc)
                .Replace("&a", a.ToString())
                .Replace("&b", bDmg.ToString())
                .Replace("&c", perHit.ToString())
                .Replace("&d", times.ToString())
                .Replace("&e", total.ToString())
                .Replace("(攻击力的15%)", "<color=#FF7A33>(攻击力的15%)</color>")
                .Replace("(攻击力的10%)", "<color=#FF7A33>(攻击力的10%)</color>");
        }
    }
}
