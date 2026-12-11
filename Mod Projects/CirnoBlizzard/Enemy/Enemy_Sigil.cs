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
    /// 冰封魔印 AI
    /// 自身不主动排技能，仅在琪露诺=暴风雪施放技能后按顺序复读；目标优先选择被动锁定的调查员。
    /// </summary>
    public class Enemy_Sigil : AI
    {
        public override Skill SkillSelect(int ActionCount)
        {
            return null;
        }

        public override List<BattleChar> TargetSelect(Skill SelectedSkill)
        {
            if (SelectedSkill != null)
            {
                string targetKey = SelectedSkill.MySkill.Target.Key;
                if (targetKey == GDEItemKeys.s_targettype_all_enemy)
                {
                    return new List<BattleChar>(BattleSystem.instance.AllyTeam.AliveChars);
                }

                B_Sigil_P sigilBuff = this.BChar.BuffReturn("B_Sigil_P", false) as B_Sigil_P;
                BattleChar locked = sigilBuff != null ? sigilBuff.GetLockedTarget() : null;
                if (locked != null && !locked.IsDead)
                {
                    return new List<BattleChar> { locked };
                }
            }
            return base.TargetSelect(SelectedSkill);
        }
    }
}
