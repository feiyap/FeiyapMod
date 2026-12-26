public class S_LucyC_7 : Skill_Extended
{
	public override void SkillKill(SkillParticle SP)
	{
		base.SkillKill(SP);
		BattleSystem.instance.AllyTeam.AP += 3;
	}
}
