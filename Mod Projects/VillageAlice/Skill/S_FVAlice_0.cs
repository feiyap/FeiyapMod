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
    /// 梦境信件
    /// 处于[梦境]时，再次释放一次此技能。
    /// 【童话】：手牌中随机一个调查队员的技能被【童话】化。
    /// </summary>
    public class S_FVAlice_0 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (this.BChar != null && this.BChar.BuffFind("B_FVAlice_P_1", false) && Targets != null && Targets.Count > 0)
            {
                BattleSystem.DelayInput(this.PlusAttack(Targets[0], SkillD));
            }

            if (this.MySkill != null && this.MySkill.ExtendedFind_DataName("SkillExtended_Fairytale") != null && BattleSystem.instance != null)
            {
                List<Skill> list = new List<Skill>();
                foreach (Skill sk in BattleSystem.instance.AllyTeam.Skills)
                {
                    if (sk == null || sk == this.MySkill)
                    {
                        continue;
                    }
                    if (sk.Master == null || sk.Master.IsLucyNoC)
                    {
                        continue;
                    }
                    if (sk.MySkill != null && sk.MySkill.KeyID == "S_FVAlice_5_0")
                    {
                        continue;
                    }
                    if (sk.ExtendedFind_DataName("SkillExtended_Fairytale") != null)
                    {
                        continue;
                    }
                    list.Add(sk);
                }

                if (list.Count > 0)
                {
                    Skill chosen = list.Random(this.BChar.GetRandomClass().Main);
                    chosen.ExtendedAdd(Skill_Extended.DataToExtended("SkillExtended_Fairytale"));
                }
            }
        }

        public IEnumerator PlusAttack(BattleChar hit, Skill SkillD)
        {
            yield return new WaitForSecondsRealtime(0.3f);
            Skill skill = SkillD.CloneSkill(true, this.BChar, null, false);
            if (this.BChar != null && !this.BChar.Dummy && !this.BChar.IsDead)
            {
                if (hit != null && !hit.IsDead)
                {
                    this.BChar.ParticleOut(this.MySkill, skill, hit);
                }
                else if (BattleSystem.instance != null && BattleSystem.instance.EnemyList.Count > 0)
                {
                    this.BChar.ParticleOut(this.MySkill, skill, this.BChar.BattleInfo.EnemyList.Random(this.BChar.GetRandomClass().Main));
                }
            }
            yield break;
        }
    }
}
