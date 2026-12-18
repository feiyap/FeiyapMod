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
    /// 焦糖味下午茶
    /// 【童话】：反转手牌中所有技能的【童话】化状态。
    /// </summary>
    public class S_FVAlice_3 : Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (this.MySkill != null && this.MySkill.ExtendedFind_DataName("SkillExtended_Fairytale") != null && BattleSystem.instance != null)
            {
                List<Skill> list = new List<Skill>(BattleSystem.instance.AllyTeam.Skills);
                foreach (Skill sk in list)
                {
                    if (sk == null || sk == this.MySkill)
                    {
                        continue;
                    }

                    if (sk.ExtendedFind_DataName("SkillExtended_Fairytale") != null)
                    {
                        sk.ExtendedDelete_Dataname("SkillExtended_Fairytale");
                    }
                    else
                    {
                        // 过滤露西技能、基础默认技以及明确不会被童话化的「潮汐失重」
                        if (sk.Master == null || sk.Master.IsLucyNoC)
                        {
                            continue;
                        }
                        if (sk.MySkill != null && (sk.MySkill.KeyID == "S_DefultSkill_0"
                            || sk.MySkill.KeyID == "S_DefultSkill_1"
                            || sk.MySkill.KeyID == "S_DefultSkill_2"
                            || sk.MySkill.KeyID == "S_FVAlice_5_0"))
                        {
                            continue;
                        }
                        sk.ExtendedAdd(Skill_Extended.DataToExtended("SkillExtended_Fairytale"));
                    }
                }
            }
        }
    }
}
