public class UnknownSeed_Ex : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		NoClone = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance.AllyTeam.DiscardCount <= 0)
		{
			SelfDestroy();
		}
		if (BattleSystem.instance.AllyTeam.Skills.Count > 0 && BattleSystem.instance.AllyTeam.Skills[BattleSystem.instance.AllyTeam.Skills.Count - 1] != MySkill)
		{
			SelfDestroy();
		}
	}
}
