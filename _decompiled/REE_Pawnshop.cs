using GameDataEditor;
using UnityEngine;
using UnityEngine.UI;

public class REE_Pawnshop : MonoBehaviour
{
	public InventoryManager MainInven;

	public Button ApplyBtn;

	private void Start()
	{
		MainInven.CreateInven(1);
	}

	private void Update()
	{
		if (MainInven.InventoryItems[0] != null && (MainInven.InventoryItems[0] is Item_Equip || MainInven.InventoryItems[0] is Item_Passive || MainInven.InventoryItems[0] is Item_Active))
		{
			ApplyBtn.interactable = true;
		}
		else
		{
			ApplyBtn.interactable = false;
		}
	}

	public void Apply()
	{
		MainInven.DelItem(0);
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key, 1));
	}
}
