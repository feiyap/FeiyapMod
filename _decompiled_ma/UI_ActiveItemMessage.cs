using System.Collections.Generic;

public class UI_ActiveItemMessage : UI
{
	public InventoryManager EquipedItem;

	public InventoryManager NewItem;

	public ItemBase OriginalItem;

	public void ActiveEquip()
	{
		InventoryManager myManager = OriginalItem.MyManager;
		PartyInventory.Ins.ActiveInven.InventoryItems[0] = OriginalItem;
		PartyInventory.Ins.ActiveInven.ItemUpdateFromInven();
		PartyInventory.Ins.ActiveInven.ActiveChargeImageOn();
		myManager.DelItem(OriginalItem);
		myManager.ItemUpdateFromInven();
		SelfDestroy();
	}

	public override void Start()
	{
		base.Start();
		List<ItemBase> list = new List<ItemBase>();
		list.Add(PartyInventory.Ins.ActiveInven.InventoryItems[0]);
		EquipedItem.CreateInven(list);
		List<ItemBase> list2 = new List<ItemBase>();
		list2.Add(OriginalItem);
		NewItem.CreateInven(list2);
	}
}
