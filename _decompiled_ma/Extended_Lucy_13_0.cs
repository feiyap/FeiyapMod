public class Extended_Lucy_13_0 : Skill_Extended
{
	public Extended_Lucy_13 MyMainEx;

	public override void SkillUseHandIsFreeUseing()
	{
		MyMainEx.TeamSkill.Remove(MySkill);
		if (MyMainEx.TeamSkill.Count != 0)
		{
			Skill skill = MyMainEx.TeamSkill[0];
			BattleTeam.SkillRandomUse(skill.Master, skill, Debuff: false, Quick: false, UseButton: false);
		}
	}
}
