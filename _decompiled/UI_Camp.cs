using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class UI_Camp : UI, ITEM_USE
{
	public InventoryManager Inven = new InventoryManager();

	public CampUI Main;

	private PadLayout InvenLayout;

	private bool ReOpen;

	private new void Start()
	{
		List<ItemBase> list = new List<ItemBase>();
		list.AddRange(PlayData.TSavedata.Inventory);
		Inven.CreateInven(list);
		if (GamepadManager.IsPad)
		{
			InvenLayout = new PadLayout
			{
				ColumnNum = 9,
				Index = GamepadManager.LayoutMax,
				CanChangeLayout = false,
				Size = new Vector2(80f, 80f),
				TargetType = typeof(ItemSlot),
				LayoutType = typeof(UI_Camp)
			};
			for (int i = 0; i < Inven.Align.transform.childCount; i++)
			{
				InvenLayout.Targets.Add(Inven.Align.transform.GetChild(i).GetComponent<RectTransform>());
			}
			GamepadManager.IsLayoutMode = true;
			GamepadManager.Add(InvenLayout, change: true);
		}
		ReOpen = false;
	}

	public void ItemUse(ItemObject select)
	{
		bool flag = false;
		if (select.Item.itemkey == GDEItemKeys.Item_Consume_GoldenBread)
		{
			PlayData.TSavedata.PartyPlusStat.maxhp += 3;
			foreach (Character item in PlayData.TSavedata.Party)
			{
				if (item.Passive is P_Phoenix)
				{
					(item.Passive as P_Phoenix).Eat();
				}
				else
				{
					item.HealHP((int)Misc.PerToNum(item.get_stat.maxhp, 40f), view: true);
				}
			}
			flag = true;
		}
		if (select.Item.itemkey == GDEItemKeys.Item_Consume_Bread)
		{
			foreach (Character item2 in PlayData.TSavedata.Party)
			{
				if (item2.Passive is P_Phoenix)
				{
					(item2.Passive as P_Phoenix).Eat();
				}
				else
				{
					item2.HealHP((int)Misc.PerToNum(item2.get_stat.maxhp, 20f), view: true);
				}
			}
			flag = true;
		}
		if (select.Item.itemkey == GDEItemKeys.Item_Misc_Item_Skill)
		{
			foreach (Character item3 in PlayData.TSavedata.Party)
			{
				item3.HealHP((int)Misc.PerToNum(item3.get_stat.maxhp, 14f), view: true);
			}
			flag = true;
		}
		if (select.Item is Item_Scroll)
		{
			foreach (Character item4 in PlayData.TSavedata.Party)
			{
				item4.HealHP((int)Misc.PerToNum(item4.get_stat.maxhp, 8f), view: true);
			}
			flag = true;
		}
		if (select.Item.itemkey == GDEItemKeys.Item_Consume_Herb)
		{
			foreach (Character item5 in PlayData.TSavedata.Party)
			{
				item5.Buff_FieldAdd(GDEItemKeys.Buff_B_HerbBuff);
			}
			flag = true;
		}
		if (select.Item.itemkey == GDEItemKeys.Item_Consume_GoldenApple)
		{
			PlayData.TSavedata.PartyPlusStat.cri += 4f;
			PlayData.TSavedata.PartyPlusStat.hit += 4f;
			foreach (Character item6 in PlayData.TSavedata.Party)
			{
				if (item6.Passive is P_Phoenix)
				{
					(item6.Passive as P_Phoenix).Eat();
				}
			}
			flag = true;
		}
		if (!Main.MainCampScript.SweetPotato)
		{
			if (select.Item.itemkey == GDEItemKeys.Item_Equip_SweetPotato)
			{
				foreach (Character item7 in PlayData.TSavedata.Party)
				{
					if (item7.Passive is P_Phoenix)
					{
						(item7.Passive as P_Phoenix).Eat();
					}
					item7.HealHP((int)Misc.PerToNum(item7.get_stat.maxhp, 10f), view: true);
				}
				Item_Equip obj = ItemBase.GetItem(GDEItemKeys.Item_Equip_SweetPotato_0) as Item_Equip;
				obj.Enchant = (select.Item as Item_Equip).Enchant;
				obj.Curse = (select.Item as Item_Equip).Curse;
				obj._Isidentify = true;
				InventoryManager.Reward(obj);
				flag = true;
				Main.MainCampScript.SweetPotato = true;
			}
			if (select.Item.itemkey == GDEItemKeys.Item_Equip_SweetPotato_0)
			{
				foreach (Character item8 in PlayData.TSavedata.Party)
				{
					if (item8.Passive is P_Phoenix)
					{
						(item8.Passive as P_Phoenix).Eat();
					}
					item8.HealHP((int)Misc.PerToNum(item8.get_stat.maxhp, 15f), view: true);
				}
				Item_Equip obj2 = ItemBase.GetItem(GDEItemKeys.Item_Equip_SweetPotato_1) as Item_Equip;
				obj2.Enchant = (select.Item as Item_Equip).Enchant;
				obj2.Curse = (select.Item as Item_Equip).Curse;
				obj2._Isidentify = true;
				InventoryManager.Reward(obj2);
				flag = true;
				Main.MainCampScript.SweetPotato = true;
			}
		}
		if (flag)
		{
			PlayData.TSavedata.UseItemKeys.Add(select.Item.itemkey);
			ReOpen = true;
			Delete();
			select.Item.MyManager.DelItem(select.Item, 1);
			Main.CampButton();
			MasterAudio.PlaySound("CampFire_Fire");
		}
	}

	public override void Delete()
	{
		if (Main != null)
		{
			Main.CampUIOn(ReOpen);
		}
		base.Delete();
		GamepadManager.Remove(InvenLayout);
		PartyInventory.InvenM.ItemUpdateFromInven();
	}

	public override void SelfDestroy()
	{
		base.SelfDestroy();
	}
}
