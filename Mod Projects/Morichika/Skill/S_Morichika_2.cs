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
	/// 溢价
	/// 使目标技能在本场战斗中费用提升 1 点、造成的伤害量/治疗量提升 &a% (&user最大体力值的100%)。
	/// 使目标技能的持有者获得“保修服务”。
	/// </summary>
    public class S_Morichika_2:Skill_Extended
    {
        public override bool SkillTargetSelectExcept(Skill ExceptSkill)
        {
            return ExceptSkill == this.MySkill;
        }

        public override void SkillTargetSingle(List<Skill> Targets)
        {
            base.SkillTargetSingle(Targets);

            if (Targets == null || Targets.Count == 0 || Targets[0] == null)
            {
                return;
            }

            SE_Morichika_2 extended = Skill_Extended.DataToExtended("SE_Morichika_2") as SE_Morichika_2;
            if (extended == null)
            {
                extended = new SE_Morichika_2();
            }
            extended.SourceChar = this.BChar;
            Targets[0].ExtendedAdd_Battle(extended);

            if (Targets[0].Master != null)
            {
                Targets[0].Master.BuffAdd("B_Morichika_P", this.BChar);
            }
        }

        public override string DescExtended(string desc)
        {
            int bonus = this.BChar != null ? (int)this.BChar.GetStat.maxhp : 0;
            string username = this.BChar != null ? this.BChar.Info.Name : "";
            return base.DescExtended(desc).Replace("&a", bonus.ToString()).Replace("&user", username);
        }
    }
}