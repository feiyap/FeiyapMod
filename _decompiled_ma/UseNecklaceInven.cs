using GameDataEditor;

public class UseNecklaceInven : InventoryManager
{
	public UseNecklaceUI Main;

	public override bool OnDropSlot(ItemBase inputitem)
	{
		if (inputitem.itemkey == GDEItemKeys.Item_Active_LucysNecklace || inputitem.itemkey == GDEItemKeys.Item_Active_LucysNecklace2 || inputitem.itemkey == GDEItemKeys.Item_Active_LucysNecklace3 || inputitem.itemkey == GDEItemKeys.Item_Active_LucysNecklace4)
		{
			Main.On();
			return false;
		}
		return true;
	}
}
