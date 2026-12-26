using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

namespace PItem;

public class Suitecase_SwimDLC : PassiveItemBase, IP_BattleStart_Ones, IP_BattleEnd
{
	public List<ItemBase> ib = new List<ItemBase>();

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BattleStart(BattleSystem Ins)
	{
		ShinyEffect();
		base.Deactiveitem = true;
		SelectItemUI component = UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>();
		List<string> list = new List<string>();
		List<string> list2 = new List<string>
		{
			GDEItemKeys.Item_Passive_IceBox_SwimDLC,
			GDEItemKeys.Item_Passive_PhotoCamera_SwimDLC,
			GDEItemKeys.Item_Passive_SandCastle_SwimDLC,
			GDEItemKeys.Item_Passive_WaterplayTube_SwimDLC
		};
		for (int i = 0; i < PlayData.TSavedata.Passive_Itembase.Count; i++)
		{
			if (PlayData.TSavedata.Passive_Itembase[i] != null)
			{
				if (list2.Contains(PlayData.TSavedata.Passive_Itembase[i].itemkey))
				{
					list2.Remove(PlayData.TSavedata.Passive_Itembase[i].itemkey);
				}
				list.Add(PlayData.TSavedata.Passive_Itembase[i].itemkey);
			}
		}
		if (!CharacterSkinData.SteamDLCCheck(3193720u))
		{
			list.AddRange(CharacterSkinData.CasinoDLCItemKeyList);
		}
		ib = new List<ItemBase>();
		ib.AddRange(PlayData.GetPassive_NoOverlap(4, list, Duplicatepossible: true, combateffectonly: true, LockDrop: true));
		bool flag = false;
		if (list2.Count > 0)
		{
			foreach (ItemBase item in ib)
			{
				if (list2.Contains(item.itemkey))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ib.RemoveAt(0);
				ib.Add(ItemBase.GetItem(list2.Random(BattleSystem.instance.DummyChar.GetRandomClass().Main)));
			}
		}
		ib.ForEach(delegate(ItemBase v)
		{
			v.IsBattleTempItem = true;
		});
		component.Init(ib, FirstEquip);
	}

	private void FirstEquip(ItemBase item)
	{
		GetEquipEffect(item);
		SelectItemUI component = UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>();
		ib.Remove(item);
		component.Init(ib, GetEquipEffect);
	}

	private void GetEquipEffect(ItemBase item)
	{
		item.IsBattleTempItem = true;
		PlayData.TSavedata.Passive_Itembase.Add(item);
		BattleSystem.DelayInputAfter(After(item));
	}

	private IEnumerator After(ItemBase item)
	{
		yield return new WaitForFixedUpdate();
		if (item is Item_Passive && (item as Item_Passive).ItemScript is IP_BattleStart_Ones iP_BattleStart_Ones)
		{
			iP_BattleStart_Ones.BattleStart(BattleSystem.instance);
		}
	}

	public void BattleEnd()
	{
		base.Deactiveitem = false;
	}
}
