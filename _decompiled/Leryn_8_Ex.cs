public class Leryn_8_Ex : BuffSkillExHand
{
	public override void Init()
	{
		base.Init();
		APChange = -1;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance.AllyTeam.Skills.Count > 5)
		{
			SelfDestroy();
		}
	}

	public override void SkillUseHand(BattleChar Target)
	{
		base.SkillUseHand(Target);
		MainBuff.SelfStackDestroy();
	}
}
