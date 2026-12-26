using System;
using System.Collections.Generic;
using UnityEngine;

public class SelectEquip : MonoBehaviour
{
	public List<ItemBase> EquipList = new List<ItemBase>();

	public InventoryManager MainInven;

	private int Count;

	private int ItemClassNum;

	private SelectItemUI seUI;

	public void SelectEquipWindow(int count, int itemClassNum, Action func = null)
	{
		EquipList.Clear();
		Count = count;
		ItemClassNum = itemClassNum;
		seUI = UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>();
		List<ItemBase> equip_NoOverlap = PlayData.GetEquip_NoOverlap(ItemClassNum, Count, Duplicatepossible: false);
		EquipList.AddRange(equip_NoOverlap);
		seUI.Init(EquipList);
	}
}
