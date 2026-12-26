using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class REE_BlackSmith : MonoBehaviour
{
	public InventoryManager MainInven;

	public List<ItemBase> EquipList = new List<ItemBase>();

	public List<ItemBase> PassiveList = new List<ItemBase>();

	public SelectItemUI RS;

	public GameObject RSObject;

	public Button ApplyBtn;

	private int ItemCount = 3;

	private void Start()
	{
		MainInven.CreateInven(1);
	}

	private void Update()
	{
		if (MainInven.InventoryItems[0] != null && (MainInven.InventoryItems[0] is Item_Equip || MainInven.InventoryItems[0] is Item_Passive))
		{
			ApplyBtn.interactable = true;
		}
		else
		{
			ApplyBtn.interactable = false;
		}
	}

	public void Change()
	{
		RS = UIManager.InstantiateActive(RSObject).GetComponent<SelectItemUI>();
		RS.Init(3, MainInven);
		EquipList.Clear();
		PassiveList.Clear();
		GetComponent<UI>().SelfDestroy();
	}
}
