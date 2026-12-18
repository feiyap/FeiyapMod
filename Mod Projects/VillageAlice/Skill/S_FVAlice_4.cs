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

namespace VillageAlice
{
    /// <summary>
    /// 梦境速递
    /// 根据处于梦境的目标数量追加攻击。追加攻击造成混乱伤害。每次追加攻击造成&a点伤害(攻击力的50%)。
    /// 【童话】：消耗法力值并释放&user的固定能力。
    /// </summary>
    public class S_FVAlice_4 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (BattleSystem.instance == null || this.BChar == null)
            {
                return;
            }

            int count = 0;
            foreach (BattleChar bc in BattleSystem.instance.AllyList)
            {
                if (bc != null && bc.BuffFind("B_FVAlice_P_1", false))
                {
                    count++;
                }
            }

            BattleChar primaryTarget = (Targets != null && Targets.Count > 0) ? Targets[0] : null;
            for (int i = 0; i < count; i++)
            {
                BattleSystem.DelayInputAfter(this.Attack(primaryTarget));
            }

            if (this.MySkill != null && this.MySkill.ExtendedFind_DataName("SkillExtended_Fairytale") != null)
            {
                if (this.BChar.Info != null && this.BChar.Info.BasicSkill != null && this.BChar.Info.BasicSkill.SkillInfo != null)
                {
                    BattleSystem.DelayInput(this.Delay(this.BChar.Info.BasicSkill.SkillInfo.KeyID, Targets));
                }
            }
        }

        public IEnumerator Delay(string SkillD, List<BattleChar> Targets)
        {
            if (this.BChar == null || this.BChar.IsDead || BattleSystem.instance == null)
            {
                yield break;
            }

            Skill skill = Skill.TempSkill(SkillD, this.BChar, this.BChar.MyTeam);
            skill.isExcept = true;
            skill.NotCount = true;

            yield return new WaitForSecondsRealtime(0.1f);

            // 消耗法力值：有多少扣多少，仍然释放
            int cost = Math.Max(0, skill.AP);
            if (cost > 0 && BattleSystem.instance.AllyTeam != null)
            {
                BattleSystem.instance.AllyTeam.AP = Math.Max(0, BattleSystem.instance.AllyTeam.AP - cost);
            }

            Skill castSkill = skill.CloneSkill(true, skill.Master, null, false);
            string targetType = castSkill.TargetTypeKey;
            bool isAllyTarget = targetType == GDEItemKeys.s_targettype_ally
                || targetType == GDEItemKeys.s_targettype_self
                || targetType == GDEItemKeys.s_targettype_all_ally;

            if (isAllyTarget)
            {
                yield return BattleSystem.instance.ForceAction(castSkill, this.BChar, false, false, true, null);
            }
            else if (Targets != null && Targets.Count > 0 && Targets[0] != null && !Targets[0].IsDead)
            {
                yield return BattleSystem.instance.ForceAction(castSkill, Targets[0], false, false, true, null);
            }
            else
            {
                yield return BattleSystem.instance.SkillRandomUseIenum(castSkill.Master, castSkill, false, true, false);
            }

            yield break;
        }

        public IEnumerator Attack(BattleChar bc)
        {
            yield return new WaitForSecondsRealtime(0.5f);

            if (this.BChar == null || this.BChar.IsDead || BattleSystem.instance == null)
            {
                yield break;
            }

            Skill skill = Skill.TempSkill("S_FVAlice_4_0", this.BChar, this.BChar.MyTeam);
            skill.isExcept = true;
            skill.FreeUse = true;
            skill.PlusHit = true;

            if (bc != null && !bc.IsDead)
            {
                this.BChar.ParticleOut(skill, bc);
            }
            else if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
            {
                this.BChar.ParticleOut(skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(this.BChar.GetRandomClass().Main));
            }

            yield break;
        }

        public override string DescExtended(string desc)
        {
            int dmg = this.BChar != null ? (int)(this.BChar.GetStat.atk * 0.5f) : 0;
            string userName = this.BChar != null && this.BChar.Info != null ? this.BChar.Info.Name : "";
            return base.DescExtended(desc)
                .Replace("&a", dmg.ToString())
                .Replace("&user", userName);
        }
    }
}
