using System.Collections.Generic;

public class Extended_Lucy_7_0 : Skill_Extended
{
	public Extended_Lucy_7 MyMainEx;

	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		MyMainEx.TeamSkill.Remove(MySkill);
		if (MyMainEx.TeamSkill.Count != 0)
		{
			Skill skill = MyMainEx.TeamSkill.Random(BChar.GetRandomClass().Main);
			BattleTeam.SkillRandomUse(skill.Master, skill, Debuff: false, Quick: false, UseButton: false);
		}
	}
}
