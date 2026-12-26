using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

namespace EItem;

public class Morph : EquipBase, IP_BattleStart_Ones
{
	public override void Init()
	{
		base.Init();
		MyItem.UseScriptSnapshot = true;
	}

	private List<ItemBase> GetEquip()
	{
		List<ItemBase> list = new List<ItemBase>();
		foreach (ItemBase item2 in PlayData.ALLITEMLIST)
		{
			if (item2 is Item_Equip && (item2 as Item_Equip).ItemClassNum == 4 && !item2.GetNoDrop && item2.itemkey != GDEItemKeys.Item_Equip_Morph && item2.itemkey != GDEItemKeys.Item_Equip_Replica && (!item2.GetLock || SaveManager.NowData.unlockList.UnlockItems.Contains(item2.itemkey)))
			{
				string key = (item2 as Item_Equip).MyData.Key;
				list.Add(ItemBase.GetItem(key));
			}
		}
		List<ItemBase> list2 = new List<ItemBase>();
		for (int i = 0; i < 3; i++)
		{
			ItemBase item = list.Random(BChar.GetRandomClass().Main);
			list2.Add(item);
			list.Remove(item);
		}
		return list2;
	}

	public void BattleStart(BattleSystem Ins)
	{
		UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(GetEquip(), GetEquipEffect);
	}

	private void GetEquipEffect(ItemBase item)
	{
		BattleSystem.DelayInputAfter(After(item));
	}

	private IEnumerator After(ItemBase item)
	{
		yield return new WaitForFixedUpdate();
		string plusTooltipDesc = MyItem.ItemScript.PlusTooltipDesc;
		MyItem.ItemScript = (item as Item_Equip).ItemScript;
		MyItem.ItemScript.PlusTooltipDesc = plusTooltipDesc + (item as Item_Equip).GetDescription;
		BChar.Info.ForceGetStat();
		yield return new WaitForFixedUpdate();
		if (MyItem.ItemScript is IP_BattleStart_Ones iP_BattleStart_Ones)
		{
			iP_BattleStart_Ones.BattleStart(BattleSystem.instance);
		}
	}
}
