using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using TileTypes;
using UnityEngine;

public class StageChest : MonoBehaviour
{
	public SpriteRenderer Sprite;

	public int ClassNum;

	public EventObject MyEventObj;

	public EventObject MapObject;

	public Sprite Chest0;

	public Sprite Chest1;

	public Sprite Chest2;

	public Sprite Chest3;

	public Sprite Chest4;

	public void Update()
	{
	}

	public void init()
	{
		if ((MapObject.Tile.Info.Type as ItemEvent).EquipReward != null)
		{
			ClassNum = 0;
			return;
		}
		int num = RandomManager.RandomInt(RandomClassKey.StageChest, 0, 100);
		if (num < 15)
		{
			ClassNum = 0;
		}
		else if (num < 40)
		{
			ClassNum = 1;
		}
		else if (num < 93)
		{
			ClassNum = 2;
		}
		else if (num < 98)
		{
			ClassNum = 3;
		}
		else
		{
			ClassNum = 4;
		}
	}

	public void EnterChange()
	{
		FieldSystem.instance.CamChange(Mode: true);
	}

	public void Open()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Misc_Item_Key) >= 1)
		{
			if (ClassNum < 3 && ClassNum != 0 && PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_CursedMask) != null && RandomManager.RandomPer(GDEItemKeys.Item_Passive_CursedMask, 100, 35))
			{
				(PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_CursedMask).ItemScript as PassiveItemBase).ShinyEffect();
				if (ClassNum < 3)
				{
					ClassNum++;
				}
			}
			PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Misc_Item_Key, 1);
			MyEventObj.Useless();
			MapObject.Useless();
			MyEventObj.GetComponent<Animator>().Play("ChestOpen");
			if ((MapObject.Tile.Info.Type as ItemEvent).EquipReward != null)
			{
				InventoryManager.Reward((MapObject.Tile.Info.Type as ItemEvent).EquipReward);
			}
			else
			{
				List<ItemBase> list = new List<ItemBase>();
				if (ClassNum == 0)
				{
					UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(new List<ItemBase>
					{
						PlayData.GetPassiveRandom(),
						PlayData.GetPassiveRandom()
					});
				}
				if (ClassNum == 1)
				{
					SelectItemUI component = UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>();
					List<string> list2 = new List<string>();
					List<ItemBase> list3 = new List<ItemBase>();
					do
					{
						list2.Clear();
						list2.Add(PlayData.GetEquipRandom(1));
						list2.Add(PlayData.GetEquipRandom(1));
					}
					while (!(list2[0] != list2[1]));
					foreach (string item in list2)
					{
						list3.Add(ItemBase.GetItem(item));
					}
					ItemCursed(list3);
					component.Init(list3);
				}
				if (ClassNum == 2)
				{
					SelectItemUI component2 = UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>();
					List<string> list4 = new List<string>();
					List<ItemBase> list5 = new List<ItemBase>();
					do
					{
						list4.Clear();
						list4.Add(PlayData.GetEquipRandom(2));
						list4.Add(PlayData.GetEquipRandom(2));
					}
					while (!(list4[0] != list4[1]));
					foreach (string item2 in list4)
					{
						list5.Add(ItemBase.GetItem(item2));
					}
					ItemCursed(list5);
					component2.Init(list5);
				}
				if (ClassNum == 3)
				{
					if (RandomManager.RandomPer(RandomClassKey.StageChest, 100, 50))
					{
						SelectItemUI component3 = UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>();
						List<string> list6 = new List<string>();
						List<ItemBase> list7 = new List<ItemBase>();
						do
						{
							list6.Clear();
							list6.Add(PlayData.GetEquipRandom(3));
							list6.Add(PlayData.GetEquipRandom(3));
						}
						while (!(list6[0] != list6[1]));
						foreach (string item3 in list6)
						{
							list7.Add(ItemBase.GetItem(item3));
						}
						ItemCursed(list7);
						component3.Init(list7);
					}
					else
					{
						list.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_Ancient_Chest3));
						ItemCursed(list);
						InventoryManager.Reward(list);
					}
				}
				if (ClassNum == 4)
				{
					if (SaveManager.NowData.GameOptions.Difficulty == 2)
					{
						list.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_Ancient_Chest3));
					}
					else
					{
						list.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_Ancient_Chest4));
					}
					ItemCursed(list);
					InventoryManager.Reward(list);
				}
			}
			FieldSystem.instance.FieldScript.Text_GetItem();
			MasterAudio.PlaySound("Open_BigChest");
		}
		else
		{
			MyEventObj.GetComponent<Dialogue>().Activate();
		}
	}

	public void ItemCursed(List<ItemBase> Items)
	{
		if (PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_CursedMask) == null)
		{
			return;
		}
		foreach (ItemBase Item in Items)
		{
			if (Item.GetisEquip)
			{
				(PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_CursedMask).ItemScript as PassiveItemBase).ShinyEffect();
				(Item as Item_Equip).Curse = EquipCurse.RandomCurse(Item as Item_Equip);
			}
		}
	}
}
