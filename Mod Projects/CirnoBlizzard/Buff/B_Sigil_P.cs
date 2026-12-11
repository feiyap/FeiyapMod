using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using DarkTonic.MasterAudio;
using ChronoArkMod;
using ChronoArkMod.Plugin;
using ChronoArkMod.Template;
using Debug = UnityEngine.Debug;

namespace CirnoBlizzard
{
    /// <summary>
    /// 冰封魔印
    /// 琪露诺=暴风雪释放技能后，“冰封魔印”会依次以倒计时1、2、3重复释放，然后消失。
    /// 被调查员击破时，在手中生成 1 个“雪符「完美的冰晶片」” （一次性的完美防御）。
    /// “冰封魔印”会优先攻击治疗力最高的单位。受到攻击后，会改为以最后一次的攻击者为优先攻击的目标。
    /// 当前锁定的攻击目标：&target
    /// </summary>
    public class B_Sigil_P : Buff, IP_Hit, IP_SkillUse_User_After, IP_Dead
    {
        public BattleChar LockedTarget;
        public bool HasQueued;
        public bool SelfDisappeared;

        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
            this.EnsureValidTarget();
        }

        /// <summary>
        /// 获取当前有效的锁定目标：若未锁定或目标已阵亡，则回退为治疗力最高的存活调查员。
        /// </summary>
        public BattleChar GetLockedTarget()
        {
            this.EnsureValidTarget();
            return this.LockedTarget;
        }

        private void EnsureValidTarget()
        {
            if (BattleSystem.instance == null)
            {
                return;
            }
            List<BattleChar> alive = BattleSystem.instance.AllyTeam.AliveChars;
            if (alive == null || alive.Count == 0)
            {
                this.LockedTarget = null;
                return;
            }
            if (this.LockedTarget != null && !this.LockedTarget.IsDead && alive.Contains(this.LockedTarget))
            {
                return;
            }

            BattleChar highestReg = alive[0];
            foreach (BattleChar bc in alive)
            {
                if (bc.GetStat.reg > highestReg.GetStat.reg)
                {
                    highestReg = bc;
                }
            }
            this.LockedTarget = highestReg;
        }

        public void Hit(SkillParticle SP, int Dmg, bool Cri)
        {
            if (SP != null && SP.UseStatus != null && SP.UseStatus.Info.Ally && !SP.UseStatus.IsLucy && !SP.UseStatus.IsDead)
            {
                this.LockedTarget = SP.UseStatus;
            }
        }

        /// <summary>
        /// 魔印复读释放技能后自动消失（不触发被击破奖励）。
        /// </summary>
        public void SkillUseAfter(Skill SkillD)
        {
            if (SkillD == null || SkillD.PlusHit)
            {
                return;
            }
            this.SelfDisappeared = true;
            BattleSystem.DelayInputAfter(this.DisappearCo());
        }

        private IEnumerator DisappearCo()
        {
            yield return new WaitForSeconds(0.15f);
            if (this.BChar != null && !this.BChar.IsDead)
            {
                this.BChar.Dead(true, false);
            }
        }

        /// <summary>
        /// 被调查员击破时，在手中生成 1 个“雪符「完美的冰晶片」”。
        /// </summary>
        public void Dead()
        {
            if (this.SelfDisappeared || BattleSystem.instance == null)
            {
                return;
            }
            Skill shard = Skill.TempSkill("S_Boss_Cirno_IceShard", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
            BattleSystem.instance.AllyTeam.Add(shard, true);
        }

        public override string DescExtended()
        {
            BattleChar target = this.GetLockedTarget();
            string targetName = target != null ? target.Info.Name : "无";
            return base.DescExtended().Replace("&target", targetName);
        }
    }
}
