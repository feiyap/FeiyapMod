public class SkillEn_ExchangeMana : Skill_Extended
{
	public override void DiscardSingle(bool Click)
	{
		BattleSystem.instance.AllyTeam.AP++;
		base.DiscardSingle(Click);
	}
}
