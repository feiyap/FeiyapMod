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
    /// 协同：费用大于等于2的技能
    /// 从牌库中抽取 1 个和该技能不同名的、自己的技能。
    /// </summary>
    public class SE_Morichika_C_0 : Skill_Extended
    {
        public override bool CanSkillEnforce(Skill MainSkill)
        {
            return MainSkill != null && MainSkill.MySkill != null && MainSkill.MySkill.UseAp >= 2;
        }

        public override void Init()
        {
            base.Init();
            this.OnePassive = true;
        }

        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);

            if (BattleSystem.instance == null || this.BChar == null)
            {
                return;
            }

            List<Skill> candidates = new List<Skill>();
            foreach (Skill sk in BattleSystem.instance.AllyTeam.Skills_Deck)
            {
                if (sk != null && sk.Master == this.BChar && sk.MySkill != null &&
                    sk.MySkill.KeyID != SkillD.MySkill.KeyID && sk.MySkill.Name != SkillD.MySkill.Name)
                {
                    candidates.Add(sk);
                }
            }

            if (candidates.Count > 0)
            {
                Skill chosen = candidates.Random(this.BChar.GetRandomClass().Main);
                BattleSystem.instance.AllyTeam.Draw(chosen, null);
            }
        }
    }
}
