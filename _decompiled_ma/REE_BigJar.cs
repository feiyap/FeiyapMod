using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class REE_BigJar : MonoBehaviour
{
	public InventoryManager MainInven;

	public List<ItemBase> Activeitems = new List<ItemBase>();

	private void Start()
	{
		Activeitems.Add(ItemBase.GetItem(GDEItemKeys.Item_Active_GoldenCoin));
		Activeitems.Add(ItemBase.GetItem(GDEItemKeys.Item_Active_Whetstone));
		MainInven.CreateInven(3);
	}

	private void Update()
	{
	}

	public void Change()
	{
		for (int i = 0; i < MainInven.InventoryItems.Count; i++)
		{
			MainInven.DelItem(i);
		}
		InventoryManager.Reward(Activeitems.Random());
		GetComponent<UI>().SelfDestroy();
	}
}
