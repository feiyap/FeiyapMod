using System;
using System.Collections.Generic;
using GameDataEditor;

public class CharEquipInven : InventoryManager
{
	public Character Info;

	public override bool AddNewItem(int ItemNum, ItemBase Item)
	{
		List<IP_EquipItem> list = new List<IP_EquipItem>();
		foreach (ItemBase item in Info.Equip)
		{
			if (item != null && (item as Item_Equip).ItemScript is IP_EquipItem)
			{
				list.Add((item as Item_Equip).ItemScript as IP_EquipItem);
			}
		}
		list.Add((Item as Item_Equip).ItemScript as IP_EquipItem);
		foreach (IP_EquipItem item2 in list)
		{
			if (item2 != null)
			{
				UIManager.inst.StartCoroutine(item2.ItemEquip(Item as Item_Equip));
			}
		}
		int maxhp = Info.get_stat.maxhp;
		float per = Misc.NumToPer(maxhp, Info.Hp);
		base.AddNewItem(ItemNum, Item);
		Info.ForceGetStat();
		if (maxhp == Info.get_stat.maxhp)
		{
			return true;
		}
		float num = Misc.PerToNum(Info.get_stat.maxhp, per);
		int hp = (int)Math.Round(num);
		if (num > 0f && num < 1f)
		{
			hp = 1;
		}
		Info.Hp = hp;
		if (Info.Hp >= Info.get_stat.maxhp)
		{
			Info.Hp = Info.get_stat.maxhp;
		}
		return true;
	}

	public override void DragItem(int ItemNum)
	{
		List<IP_DragEquip> list = new List<IP_DragEquip>();
		foreach (ItemBase item in Info.Equip)
		{
			if (item != null && (item as Item_Equip).ItemScript is IP_DragEquip)
			{
				list.Add((item as Item_Equip).ItemScript as IP_DragEquip);
			}
		}
		list.Add((base.InventoryItems[ItemNum] as Item_Equip).ItemScript as IP_DragEquip);
		foreach (IP_DragEquip item2 in list)
		{
			if (item2 != null)
			{
				UIManager.inst.StartCoroutine(item2.DragEquip(base.InventoryItems[ItemNum] as Item_Equip));
			}
		}
		float per = Misc.NumToPer(Info.get_stat.maxhp, Info.Hp);
		base.DragItem(ItemNum);
		Info.ForceGetStat();
		float num = Misc.PerToNum(Info.get_stat.maxhp, per);
		int hp = (int)Math.Round(num);
		if (num > 0f && num < 1f)
		{
			hp = 1;
		}
		Info.Hp = hp;
		if (Info.Hp >= Info.get_stat.maxhp)
		{
			Info.Hp = Info.get_stat.maxhp;
		}
	}

	public override bool OnDropSlot(ItemBase inputitem)
	{
		if ((inputitem.itemkey == GDEItemKeys.Item_Equip_FoxOrb || inputitem.itemkey == GDEItemKeys.Item_Equip_FoxOrb_0) && !Misc.IsFemale(Info.KeyData))
		{
			return true;
		}
		if (inputitem.itemkey == GDEItemKeys.Item_Equip_Guitar && Info.GetData.Role.Key != GDEItemKeys.CharRole_Role_Support)
		{
			return true;
		}
		if (FindItem(inputitem.itemkey) != 0)
		{
			return true;
		}
		return base.OnDropSlot(inputitem);
	}
}
