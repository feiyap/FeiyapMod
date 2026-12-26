using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

public class RE_StarPillar : RandomEventBaseScript
{
	public int Num;

	public bool fail;

	public string PotionKey;

	public bool pillarinit;

	public override void EventInit()
	{
		base.EventInit();
		PotionKey = InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion)[0].itemkey;
	}

	public override void EventOpen()
	{
		base.EventOpen();
		ItemUpdate();
		if (!pillarinit)
		{
			pillarinit = true;
			ButtonTextChange(0, base.Orderstrings[0], base.Orderstrings[1]);
			ButtonTextChange(1, base.Orderstrings[2], base.Orderstrings[3]);
		}
	}

	public void ItemUpdate()
	{
		MyInven.DelItem(0);
		MyInven.DelItem(1);
		MyInven.DelItem(2);
		if (Num == 0)
		{
			MyInven.AddNewItem(1, ItemBase.GetItem(PotionKey));
		}
		else if (Num == 1)
		{
			MyInven.AddNewItem(ItemBase.GetItem(GDEItemKeys.Item_Consume_Herb));
			MyInven.AddNewItem(ItemBase.GetItem(GDEItemKeys.Item_Consume_SodaWater));
			MyInven.AddNewItem(ItemBase.GetItem(GDEItemKeys.Item_Consume_SmallBarrierMachine));
		}
		else if (Num == 2)
		{
			MyInven.AddNewItem(1, ItemBase.GetItem(GDEItemKeys.Item_Consume_Celestial));
		}
	}

	public override void UseButton1()
	{
		base.UseButton1();
		if (fail)
		{
			fail = false;
			MasterAudio.PlaySound("MapMove");
			Enter();
		}
		else if (Num == 0)
		{
			if (RandomManager.RandomPer(MainData.Key, 100, 33))
			{
				List<ItemBase> list = new List<ItemBase>();
				foreach (ItemBase inventoryItem in PartyInventory.InvenM.InventoryItems)
				{
					if (inventoryItem != null && inventoryItem is Item_Potions)
					{
						list.Add(inventoryItem);
					}
				}
				if (list.Count != 0)
				{
					PartyInventory.InvenM.DelItem(list.Random(MainData.Key));
				}
				Fail();
			}
			else
			{
				Enter();
			}
		}
		else if (Num == 1)
		{
			if (RandomManager.RandomPer(MainData.Key, 100, 33))
			{
				foreach (ItemBase inventoryItem2 in PartyInventory.InvenM.InventoryItems)
				{
					if (inventoryItem2 != null && inventoryItem2 is Item_Equip)
					{
						(inventoryItem2 as Item_Equip).Curse = EquipCurse.RandomCurse(inventoryItem2 as Item_Equip);
					}
				}
				foreach (Character item in PlayData.TSavedata.Party)
				{
					foreach (ItemBase item2 in item.Equip)
					{
						if (item2 != null && item2 is Item_Equip)
						{
							(item2 as Item_Equip).Curse = EquipCurse.RandomCurse(item2 as Item_Equip);
						}
					}
				}
				Fail();
			}
			else
			{
				Enter();
			}
		}
		else if (Num == 2)
		{
			if (RandomManager.RandomPer(MainData.Key, 100, 33))
			{
				List<Skill> list2 = new List<Skill>();
				list2.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LucyCurse_CursedClock, PlayData.BattleLucy, PlayData.TempBattleTeam));
				SelectSkillList.NewSelectSkillList(back: false, ScriptLocalization.System_Item.SkillAdd, list2, LucySkillGet, ManaView: true, HideButtonView: false);
				Fail();
			}
			else
			{
				Enter();
			}
		}
	}

	public void LucySkillGet(SkillButton Mybutton)
	{
		PlayData.TSavedata.LucySkills.Add(Mybutton.Myskill.MySkill.KeyID);
	}

	public override void UseButton2()
	{
		base.UseButton2();
		if (Num == 0)
		{
			if (PlayData.Gold >= 250)
			{
				MasterAudio.PlaySound("StarElevator");
				PlayData.Gold -= 250;
				Enter();
			}
			else
			{
				EffectView.SimpleTextout(MyUI.ButtonList[1].transform, ScriptLocalization.UI_RandomEventUI.NeedGold);
			}
		}
		else if (Num == 1)
		{
			if (PlayData.Gold >= 350)
			{
				MasterAudio.PlaySound("StarElevator");
				PlayData.Gold -= 350;
				Enter();
			}
			else
			{
				EffectView.SimpleTextout(MyUI.ButtonList[1].transform, ScriptLocalization.UI_RandomEventUI.NeedGold);
			}
		}
		else if (Num == 2)
		{
			if (PlayData.Gold >= 450)
			{
				MasterAudio.PlaySound("StarElevator");
				PlayData.Gold -= 450;
				Enter();
			}
			else
			{
				EffectView.SimpleTextout(MyUI.ButtonList[1].transform, ScriptLocalization.UI_RandomEventUI.NeedGold);
			}
		}
	}

	public void Fail()
	{
		ButtonOff(1);
		fail = true;
		if (Num == 0)
		{
			ChangeDesc(base.Orderstrings[15], buttonoff: false);
			ButtonTextChange(0, base.Orderstrings[18]);
			MasterAudio.PlaySound("JoeyBreak");
		}
		else if (Num == 1)
		{
			ChangeDesc(base.Orderstrings[16], buttonoff: false);
			ButtonTextChange(0, base.Orderstrings[18]);
			MasterAudio.PlaySound("Debuff_Curse_01_2");
		}
		else if (Num == 2)
		{
			ChangeDesc(base.Orderstrings[17], buttonoff: false);
			ButtonTextChange(0, base.Orderstrings[18]);
		}
	}

	public void Enter()
	{
		if (Num == 0)
		{
			ChangeDesc(base.Orderstrings[12], buttonoff: false);
			ButtonTextChange(0, base.Orderstrings[4], base.Orderstrings[5]);
			ButtonTextChange(1, base.Orderstrings[6], base.Orderstrings[7]);
			InventoryManager.Reward(Getitem());
		}
		else if (Num == 1)
		{
			ChangeDesc(base.Orderstrings[13], buttonoff: false);
			ButtonTextChange(0, base.Orderstrings[8], base.Orderstrings[9]);
			ButtonTextChange(1, base.Orderstrings[10], base.Orderstrings[11]);
			InventoryManager.Reward(Getitem());
		}
		else if (Num == 2)
		{
			EventDisable(base.Orderstrings[14]);
			InventoryManager.Reward(Getitem());
		}
		Num++;
		ItemUpdate();
	}

	public List<ItemBase> Getitem()
	{
		List<ItemBase> list = new List<ItemBase>();
		for (int i = 0; i < MyInven.InventoryItems.Count; i++)
		{
			if (MyInven.InventoryItems[i] != null)
			{
				list.Add(ItemBase.GetItem(MyInven.InventoryItems[i].itemkey));
			}
		}
		return list;
	}
}
