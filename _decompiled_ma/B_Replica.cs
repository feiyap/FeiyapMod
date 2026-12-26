public class B_Replica : Buff, IP_BattleEnd, IP_Dead
{
	public ItemBase Item;

	public int Index;

	public void BattleEnd()
	{
		ExChangeEquip();
	}

	public void ExChangeEquip()
	{
		if (Item != null && Index != -1)
		{
			BChar.Info.Equip[Index] = Item;
		}
		SelfDestroy();
	}

	public override void Init()
	{
		base.Init();
		Index = -1;
	}

	public void Dead()
	{
		ExChangeEquip();
	}
}
