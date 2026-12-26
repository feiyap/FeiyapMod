public class SkillExtended_MBoss2_1_1 : Skill_Extended
{
	public SkillExtended_MBoss2_1_0 MyMainEx;

	public override void SkillUseHandIsFreeUseing()
	{
		MyMainEx.TeamSkill.Remove(MySkill);
		if (MyMainEx.TeamSkill.Count != 0)
		{
			Skill skill = MyMainEx.TeamSkill[0];
			BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(skill.Master, skill, Debuff: false, Quick: false, UseButton: false));
		}
	}
}
