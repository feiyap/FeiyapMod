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
	/// 破碎的心
	/// 优先抽取 1 个目标的技能。
	/// </summary>
    public class S_Boss_Cirno_Lucy_0:Skill_Extended
    {
        public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
        {
            if (Targets != null && Targets.Count > 0)
            {
                BattleSystem.instance.AllyTeam.CharacterDraw(Targets[0], null);
            }
        }
    }
}