namespace PItem;

public class SharksFin : PassiveItemBase, PassiveItem_EnableItem
{
	public override void Init()
	{
		base.Init();
		NoBattleRelic = true;
	}

	public void EnableItem()
	{
		new SelectEquip().SelectEquipWindow(5, 3);
	}
}
