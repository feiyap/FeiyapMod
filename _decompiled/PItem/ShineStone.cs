namespace PItem;

public class ShineStone : PassiveItemBase, IP_FogDamageChange
{
	public override void Init()
	{
		base.Init();
		NoBattleRelic = true;
		OnePassive = true;
	}

	public void FogDamageChange(BattleChar Char, ref int FogDamage)
	{
		FogDamage = 0;
	}
}
