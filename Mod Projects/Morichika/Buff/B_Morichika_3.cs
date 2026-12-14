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
namespace Morichika
{
    /// <summary>
    /// 抵押
    /// 当前抵押的技能是：&skill
    /// </summary>
    public class B_Morichika_3 : Buff, IP_PlayerTurn
    {
        public void Turn()
        {
            BV_Morichika bv = BattleSystem.instance.GetBattleValue<BV_Morichika>();
            if (bv == null)
            {
                bv = new BV_Morichika();
                BattleSystem.instance.BattleValues.Add(bv);
            }

            if (bv.morichika_3_skills != null && bv.morichika_3_skills.Count > 0)
            {
                List<Skill> pending = new List<Skill>(bv.morichika_3_skills);
                bv.morichika_3_skills.Clear();
                foreach (Skill skill in pending)
                {
                    if (skill != null)
                    {
                        BattleSystem.instance.AllyTeam.Add(skill, true);
                        BattleSystem.instance.AllyTeam.AP--;
                    }
                }
            }

            this.SelfDestroy();
        }

        public override string DescExtended()
        {
            string skillname = "";

            if (BattleSystem.instance != null)
            {
                BV_Morichika bv = BattleSystem.instance.GetBattleValue<BV_Morichika>();
                if (bv != null && bv.morichika_3_skills != null && bv.morichika_3_skills.Count > 0)
                {
                    skillname = string.Join("、", bv.morichika_3_skills
                        .Where(s => s != null && s.MySkill != null)
                        .Select(s => s.MySkill.Name));
                }
            }

            return this.BuffData.Description.Replace("&skill", skillname);
        }
    }
}