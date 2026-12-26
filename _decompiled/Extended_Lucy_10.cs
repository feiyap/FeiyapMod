using System.Collections.Generic;
using GameDataEditor;

public class Extended_Lucy_10 : Skill_Extended
{
	public override void TurnUpdate()
	{
		base.TurnUpdate();
		APChange--;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.AllyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_Lucy_10, BattleSystem.instance.AllyTeam.LucyChar);
	}
}
