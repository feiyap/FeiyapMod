public class SkillEn_Draw : Skill_Extended
{
	public override void SkillUseHand(BattleChar Target)
	{
		BattleSystem.instance.AllyTeam.Draw();
	}

	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP >= 2)
		{
			return true;
		}
		return false;
	}
}
