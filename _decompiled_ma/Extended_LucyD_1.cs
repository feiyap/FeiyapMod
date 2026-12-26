using System.Collections.Generic;
using GameDataEditor;

public class Extended_LucyD_1 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		MySkill.Master.MyTeam.Draw(1);
		BattleSystem.instance.AllyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_LucyD_1_T, MySkill.Master);
		BattleSystem.instance.AllyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_LucyD_1_T, MySkill.Master);
	}
}
