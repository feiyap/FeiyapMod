using System.Collections.Generic;
using GameDataEditor;

public class Extended_S_Sizz_0 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Sizz_0, BChar, BChar.MyTeam);
		skill.isExcept = true;
		skill.AP = 1;
		skill.NotCount = true;
		skill.AutoDelete = 1;
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			if (aliveChar != Targets[0] && aliveChar.BuffFind(GDEItemKeys.Buff_B_Sizz_0_T))
			{
				for (int i = 0; i < aliveChar.BuffReturn(GDEItemKeys.Buff_B_Sizz_0_T).StackNum; i++)
				{
					Targets[0].BuffAdd(GDEItemKeys.Buff_B_Sizz_0_T, BChar);
				}
				aliveChar.BuffReturn(GDEItemKeys.Buff_B_Sizz_0_T).SelfDestroy();
			}
		}
	}
}
