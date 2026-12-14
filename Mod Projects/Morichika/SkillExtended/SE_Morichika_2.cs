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
	/// 费用提升 1 点、造成的伤害量/治疗量提升 &a%。
	/// </summary>
    public class SE_Morichika_2:Skill_Extended
    {
        public BattleChar SourceChar;

        private int BonusPercent
        {
            get
            {
                BattleChar src = this.SourceChar;
                if (src == null && BattleSystem.instance != null)
                {
                    src = BattleSystem.instance.AllyList.Find(c => c != null && c.Info.KeyData == "Morichika");
                }
                if (src != null)
                {
                    return (int)src.GetStat.maxhp;
                }
                return 0;
            }
        }

        public override void Init()
        {
            base.Init();
            this.APChange = 1;
            this.UpdateBonus();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            this.UpdateBonus();
        }

        private void UpdateBonus()
        {
            int bonus = this.BonusPercent;
            this.PlusSkillPerFinal.Damage = bonus;
            this.PlusSkillPerFinal.Heal = bonus;
        }

        public override string DescExtended(string desc)
        {
            return base.DescExtended(desc).Replace("&a", this.BonusPercent.ToString());
        }
    }
}