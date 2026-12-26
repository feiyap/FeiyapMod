namespace PItem;

public class EndlessSoul : PassiveItemBase, IP_SomeOneDead
{
	public override void Init()
	{
		OnePassive = true;
		base.Init();
	}

	public void SomeOneDead(BattleChar DeadChar)
	{
		ShinyEffect();
		BattleSystem.instance.AllyTeam.AP++;
	}
}
