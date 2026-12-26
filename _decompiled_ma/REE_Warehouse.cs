using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class REE_Warehouse : MonoBehaviour
{
	private bool KeyFlag;

	public InventoryManager MainInven;

	public bool OneUse;

	public bool End;

	private void Start()
	{
		MainInven.CreateInven(1);
	}

	private void Update()
	{
		if (MainInven.InventoryItems[0].itemkey == GDEItemKeys.Item_Misc_Item_Key)
		{
			KeyFlag = true;
		}
		else
		{
			KeyFlag = false;
		}
	}

	public void UseEvent()
	{
		if (KeyFlag && !End)
		{
			MainInven.DelItemStack(0);
			if (!OneUse)
			{
				OneUse = true;
				InventoryManager.Reward(new List<ItemBase>
				{
					ItemBase.GetItem(GDEItemKeys.Item_Misc_Scrap_0),
					ItemBase.GetItem(GDEItemKeys.Item_Misc_Scrap_0),
					ItemBase.GetItem(GDEItemKeys.Item_Misc_Scrap_0)
				});
			}
			else
			{
				InventoryManager.Reward(new List<ItemBase>
				{
					ItemBase.GetItem(GDEItemKeys.Item_Misc_Scrap_1),
					ItemBase.GetItem(GDEItemKeys.Item_Misc_Scrap_1)
				});
				End = true;
			}
		}
	}
}
