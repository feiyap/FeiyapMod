public class SkillEn_ChangePlus : Skill_Extended
{
	public override void SkillUseHand(BattleChar Target)
	{
		BattleSystem.instance.AllyTeam.DiscardCount++;
		base.SkillUseHand(Target);
	}
}
