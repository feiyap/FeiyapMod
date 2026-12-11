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
	/// 烈冰之赐
	/// 攻击目标以及相邻的调查员。
	/// </summary>
    public class S_Boss_Cirno_P2_6:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            base.SkillUseSingle(SkillD, Targets);

            if (Targets[0].Info.Ally)
            {
                if (BattleSystem.instance.AllyList.Count != 1)
                {
                    int num = 0;
                    for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
                    {
                        if (BattleSystem.instance.AllyTeam.AliveChars[i] == Targets[0])
                        {
                            num = i;
                        }
                    }
                    List<BattleChar> alive = BattleSystem.instance.AllyTeam.AliveChars;
                    List<BattleChar> list = new List<BattleChar>();
                    BattleChar right = alive.Count > num + 1 ? alive[num + 1] : alive[0];
                    if (right != Targets[0] && !list.Contains(right))
                    {
                        list.Add(right);
                    }

                    BattleChar left = num != 0 ? alive[num - 1] : alive[alive.Count - 1];
                    if (left != Targets[0] && !list.Contains(left))
                    {
                        list.Add(left);
                    }

                    if (list.Count != 0)
                    {
                        Targets.AddRange(list);
                    }
                }
            }
        }
    }
}