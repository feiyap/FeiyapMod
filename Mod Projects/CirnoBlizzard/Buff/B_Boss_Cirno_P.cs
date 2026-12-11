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
    /// 渐强的暴风雪
    /// 回合开始时，获得“攻击力+9%”。
    /// 每释放 6 个非生成技能，琪露诺=暴风雪会追加释放一次“冰冻新星”。每回合仅会触发 1 次。
    /// </summary>
    public class B_Boss_Cirno_P : Buff, IP_BattleStart_Ones, IP_PlayerTurn, IP_SkillUseHand_Team, IP_SkillUse_User_After
    {
        public int Phase = 1; // 阶段
        public int Count = 6; // NOVA 计数

        private static readonly HashSet<string> SigilRepeatableSkills = new HashSet<string>
        {
            "S_Boss_Cirno_P2_2",
            "S_Boss_Cirno_P2_3",
            "S_Boss_Cirno_P2_5",
            "S_Boss_Cirno_P2_6",
            "S_Boss_Cirno_P2_7",
            "S_Boss_Cirno_P3_3"
        };

        public void BattleStart(BattleSystem Ins)
        {
            Ins.BattleExtended.Add(new BattleEvent_CirnoBlizzard());
            BattleEvent_CirnoBlizzard.Boss = (this.BChar as BattleEnemy);
            BattleEvent_CirnoBlizzard.MainP = this;
            BattleEvent_CirnoBlizzard.FreezeAP = 0;
            Phase = 1;
        }

        public void Turn()
        {
            this.PlusPerStat.Damage += 9;
            if (Count <= 0)
            {
                Count = 6;
            }
        }

        public void SKillUseHand_Team(Skill skill)
        {
            if (!skill.Master.IsLucy && !skill.IsCreatedInBattle && Count > 0)
            {
                if (Count == 1)
                {
                    BattleSystem.DelayInputAfter(this.Del());
                }
                Count -= 1;
            }
        }

        /// <summary>
        /// 琪露诺=暴风雪释放可复读技能后，通知场上所有未排队的“冰封魔印”依次以倒计时 1、2、3 重复释放。
        /// </summary>
        public void SkillUseAfter(Skill SkillD)
        {
            if (SkillD == null || SkillD.PlusHit || BattleSystem.instance == null)
            {
                return;
            }
            if (!SigilRepeatableSkills.Contains(SkillD.MySkill.KeyID))
            {
                return;
            }

            List<BattleEnemy> sigils = new List<BattleEnemy>();
            foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
            {
                if (enemy != null && !enemy.IsDead && enemy.Info.KeyData == "Enemy_Sigil")
                {
                    B_Sigil_P sigilBuff = enemy.BuffReturn("B_Sigil_P", false) as B_Sigil_P;
                    if (sigilBuff != null && !sigilBuff.HasQueued)
                    {
                        sigils.Add(enemy);
                    }
                }
            }

            if (sigils.Count == 0)
            {
                return;
            }

            string skillKey = SkillD.MySkill.KeyID;
            for (int i = 0; i < sigils.Count; i++)
            {
                BattleEnemy sigil = sigils[i];
                B_Sigil_P sigilBuff = sigil.BuffReturn("B_Sigil_P", false) as B_Sigil_P;
                sigilBuff.HasQueued = true;

                Skill repeatSkill = Skill.TempSkill(skillKey, sigil, sigil.MyTeam);
                List<BattleChar> targets = sigil.Ai.TargetSelect(repeatSkill);
                int speed = BattleSystem.instance.AllyTeam.TurnActionNum + (i + 1);
                BattleSystem.instance.EnemyCastEnqueue(sigil, repeatSkill, targets, speed, true);
            }
        }

        private IEnumerator Del()
        {
            List<BattleChar> list = new List<BattleChar>();
            Skill skill = Skill.TempSkill("S_Boss_Cirno_P1_2", this.BChar, this.BChar.MyTeam);
            list.AddRange((this.BChar as BattleEnemy).Ai.TargetSelect(skill));
            BattleSystem.instance.EnemyCastEnqueue(this.BChar as BattleEnemy, skill, list, BattleSystem.instance.AllyTeam.TurnActionNum + 1, false);
            yield break;
        }

        public override string DescExtended()
        {
            return base.DescExtended().Replace("&a", (Count).ToString());
        }
    }
}
