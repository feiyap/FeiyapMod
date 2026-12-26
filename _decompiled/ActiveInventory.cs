using GameDataEditor;
using UnityEngine.UI;

public class ActiveInventory : InventoryManager
{
	public override void UseScriptFunc(ItemObject itemob)
	{
		if (itemob.Item is Item_Active { ChargeNow: >=1 } item_Active)
		{
			if (item_Active.Data.Target.Key == "null" || item_Active.Data.Target == null)
			{
				item_Active.UseClass.Use();
			}
			else if (item_Active.Data.Target.Key == GDEItemKeys.s_targettype_ally || item_Active.Data.Target.Key == GDEItemKeys.s_targettype_deathally)
			{
				FieldSystem.instance.UseItem(item_Active.UseClass);
			}
			else if (item_Active.Data.Target.Key == GDEItemKeys.s_targettype_teleport)
			{
				FieldSystem.instance.UseItemfieldTarget(item_Active.UseClass);
			}
		}
	}

	private void Update()
	{
		if (base.InventoryItems == null)
		{
			Align.GetComponent<Image>().enabled = false;
		}
		else if (base.InventoryItems.Count == 0)
		{
			Align.GetComponent<Image>().enabled = false;
		}
		else if (base.InventoryItems[0] == null)
		{
			Align.GetComponent<Image>().enabled = false;
		}
		else if ((base.InventoryItems[0] as Item_Active).ChargeNow <= 0)
		{
			Align.GetComponent<Image>().enabled = false;
		}
		else
		{
			Align.GetComponent<Image>().enabled = true;
		}
	}
}
