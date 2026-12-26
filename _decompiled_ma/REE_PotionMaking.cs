using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;
using UnityEngine.UI;

public class REE_PotionMaking : MonoBehaviour
{
	public InventoryManager MainInven;

	public Button ApplyBtn;

	public bool flag;

	public bool UsedKey;

	private void Start()
	{
		MainInven.CreateInven(1);
		if (!flag)
		{
			List<ItemBase> list = new List<ItemBase>();
			list.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion));
			InventoryManager.Reward(list);
			flag = true;
		}
	}

	private void Update()
	{
		if (UsedKey)
		{
			ApplyBtn.interactable = false;
		}
		else if (MainInven.InventoryItems[0] != null && MainInven.InventoryItems[0].itemkey == GDEItemKeys.Item_Misc_Item_Key)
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
		List<ItemBase> list = new List<ItemBase>();
		list.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion));
		list.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion));
		InventoryManager.Reward(list);
		UsedKey = true;
	}
}
