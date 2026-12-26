public class S_Lucy_15 : Skill_Extended
{
	public override void DiscardSingle(bool Click)
	{
		base.DiscardSingle(Click);
		BattleSystem.instance.AllyTeam.Draw();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		int num = 0;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i] == MySkill)
			{
				num = i;
			}
		}
		for (int j = 0; j < BattleSystem.instance.AllyTeam.Skills.Count; j++)
		{
			if (j >= num && BattleSystem.instance.AllyTeam.Skills[j] != MySkill && num != BattleSystem.instance.AllyTeam.Skills.Count - 1 && BattleSystem.instance.AllyTeam.Skills[j].ExtendedFind("S_Lucy_15_0") == null)
			{
				S_Lucy_15_0 s_Lucy_15_ = new S_Lucy_15_0();
				s_Lucy_15_.Main = this;
				BattleSystem.instance.AllyTeam.Skills[j].ExtendedAdd(s_Lucy_15_);
			}
		}
	}
}
