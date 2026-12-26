using System.Collections.Generic;
using GameDataEditor;

public class SkillEn_Queen_1 : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.IsDamage)
		{
			return true;
		}
		return false;
	}

	public override void FixedUpdate()
	{
		PlusSkillPerFinal.Damage = 0;
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.BuffFind(GDEItemKeys.Buff_B_Queen_2_T) || aliveChar.BuffFind(GDEItemKeys.Buff_B_Queen_3_T))
			{
				PlusSkillPerFinal.Damage = 15;
				break;
			}
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.BuffFind(GDEItemKeys.Buff_B_Queen_2_T) || aliveChar.BuffFind(GDEItemKeys.Buff_B_Queen_3_T))
			{
				BattleSystem.instance.AllyTeam.Draw();
				break;
			}
		}
	}
}
