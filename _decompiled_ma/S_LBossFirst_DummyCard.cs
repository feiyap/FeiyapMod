public class S_LBossFirst_DummyCard : Skill_Extended
{
	public override void FixedUpdate()
	{
		if (BattleSystem.instance.TurnNum >= 1 && BattleSystem.instance.EffectDelays.Count == 0 && BattleSystem.instance.EffectDelaysAfter.Count == 0 && BattleSystem.instance.AllyTeam.Skills.Count >= 10)
		{
			MySkill.Except();
		}
	}
}
