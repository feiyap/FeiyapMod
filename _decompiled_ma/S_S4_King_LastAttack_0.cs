using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class S_S4_King_LastAttack_0 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		CanUseStun = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		MasterAudio.PlaySound("PullingSwordout");
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			try
			{
				if (aliveChar.BuffFind(GDEItemKeys.Buff_P_S4_King))
				{
					(aliveChar.BuffReturn(GDEItemKeys.Buff_P_S4_King) as P_King).KingSwordImage.GetComponent<Animator>().Play("KingSword_Off");
				}
			}
			catch
			{
			}
		}
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_S4_King_LastAttack, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
	}
}
