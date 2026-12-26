using System.Collections.Generic;
using GameDataEditor;

namespace UseItem;

public class DLC_Ticket_Casino : UseitemBase
{
	private List<string> AllKeys
	{
		get
		{
			List<string> list = new List<string>();
			list.AddRange(CharacterSkinData.CasinoDLCItemKeyList);
			list.Add(GDEItemKeys.Skill_S_Lucy_CasinoDLC_5);
			list.Add(GDEItemKeys.Skill_S_Lucy_CasinoDLC_6);
			list.Add(GDEItemKeys.Skill_S_Lucy_CasinoDLC_7);
			list.Add(GDEItemKeys.Skill_S_Lucy_CasinoDLC_8);
			list.Add(GDEItemKeys.Skill_S_Lucy_CasinoDLC_9);
			return list;
		}
	}

	public override bool Use()
	{
		GetItems();
		return true;
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", SaveManager.NowData.DLCTicketItems.FindAll((string v) => v.Contains("Casino")).Count.ToString()).Replace("&b", AllKeys.Count.ToString());
	}

	private void GetItems()
	{
		List<ItemBase> list = new List<ItemBase>();
		foreach (string casinoDLCItemKey in CharacterSkinData.CasinoDLCItemKeyList)
		{
			if (!SaveManager.NowData.DLCTicketItems.Contains(casinoDLCItemKey))
			{
				list.Add(ItemBase.GetItem(casinoDLCItemKey));
			}
		}
		foreach (string item in new List<string>
		{
			GDEItemKeys.Skill_S_Lucy_CasinoDLC_5,
			GDEItemKeys.Skill_S_Lucy_CasinoDLC_6,
			GDEItemKeys.Skill_S_Lucy_CasinoDLC_7,
			GDEItemKeys.Skill_S_Lucy_CasinoDLC_8,
			GDEItemKeys.Skill_S_Lucy_CasinoDLC_9
		})
		{
			if (!SaveManager.NowData.DLCTicketItems.Contains(item))
			{
				GDESkillData skilldata = new GDESkillData(item);
				list.Add(ItemBase.GetItem(skilldata));
			}
		}
		List<string> Except = new List<string>();
		Except.AddRange(PlayData.TSavedata.LucySkillList_Legendary);
		Except.AddRange(PlayData.TSavedata.PassiveList);
		Except.AddRange(PlayData.TSavedata.EquipList_Unique);
		Except.AddRange(PlayData.TSavedata.EquipList_Legendary);
		list.RemoveAll((ItemBase i) => i != null && Except.Contains(i.itemkey));
		if (list.Count > 0)
		{
			int num = 3;
			int num2 = ((list.Count >= num) ? num : list.Count);
			List<ItemBase> list2 = list.Random(RandomClassKey.Passive, num2);
			if (list2 != null && list2.Count > 0)
			{
				UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(list2, AddToSave);
			}
		}
		else
		{
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, MyItem.Price()));
		}
	}

	private void AddToSave(ItemBase item)
	{
		if (item is Item_Skill)
		{
			Item_Skill item_Skill = item as Item_Skill;
			SaveManager.NowData.DLCTicketItems.Add(item_Skill.SkillData.KeyID);
			if (item_Skill.SkillData.User == "Lucy")
			{
				PlayData.TSavedata.LucySkillList_Legendary.Add(item_Skill.SkillData.KeyID);
			}
		}
		else
		{
			SaveManager.NowData.DLCTicketItems.Add(item.itemkey);
		}
		if (item is Item_Passive)
		{
			PlayData.TSavedata.PassiveList.Add(item.itemkey);
		}
		if (item is Item_Equip)
		{
			if (item.ItemClassNum == 3)
			{
				PlayData.TSavedata.EquipList_Unique.Add(item.itemkey);
			}
			if (item.ItemClassNum == 4)
			{
				PlayData.TSavedata.EquipList_Legendary.Add(item.itemkey);
			}
		}
		InventoryManager.Reward(item);
	}
}
