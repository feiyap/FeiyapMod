namespace PItem;

public class MedicinalCup : PassiveItemBase, IP_PotionUse
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void PotionUse()
	{
		ShinyEffect();
		BattleSystem.instance.AllyTeam.AP++;
	}
}
