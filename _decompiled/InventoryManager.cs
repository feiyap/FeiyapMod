using System;
using System.Collections;
using System.Collections.Generic;
using ChronoArkMod;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
	private List<ItemBase> _items;

	public List<ItemBase> _BeforeItems;

	public GameObject Align;

	[HideInInspector]
	public GameObject ItemPrefeb;

	[HideInInspector]
	public GameObject SlotPrefeb;

	[HideInInspector]
	public GameObject ActiveSlotPrefab;

	[HideInInspector]
	public bool IsActive;

	public bool Equip;

	public bool OutEquip;

	public bool ItemView;

	public bool PassiveOnly;

	public bool NoSlot;

	public MonoBehaviour UseScript;

	public bool Nomanager;

	public List<ItemBase> InventoryItems
	{
		get
		{
			return _items;
		}
		set
		{
			_items = value;
			ItemUpdateFromInven();
		}
	}

	private void Start()
	{
	}

	public virtual void UseScriptFunc(ItemObject itemob)
	{
	}

	public static void StoreBuy(List<ItemBase> Items)
	{
		GameObject obj = UIManager.InstantiateActive(UIManager.inst.RewardUI);
		obj.GetComponent<InventoryManager>().CreateInven(Items);
		obj.GetComponent<InventoryManager>().ToInventory();
		foreach (ItemBase Item in Items)
		{
			if (Item is Item_Equip)
			{
				if (!SaveManager.NowData.unlockList.FoundEquip.Contains(Item.itemkey))
				{
					SaveManager.NowData.unlockList.FoundEquip.Add(Item.itemkey);
				}
				if (!PlayData.TSavedata.SavedNowItems.Contains(Item.itemkey))
				{
					PlayData.TSavedata.SavedNowItems.Add(Item.itemkey);
				}
			}
			if ((Item is Item_Consume || Item is Item_Potions || Item is Item_Scroll || Item is Item_Misc) && !SaveManager.NowData.unlockList.FoundConsumable.Contains(Item.itemkey))
			{
				SaveManager.NowData.unlockList.FoundConsumable.Add(Item.itemkey);
			}
			if (Item is Item_Passive)
			{
				if (!SaveManager.NowData.unlockList.FoundPassive.Contains(Item.itemkey))
				{
					SaveManager.NowData.unlockList.FoundPassive.Add(Item.itemkey);
				}
				if (!PlayData.TSavedata.SavedNowItems.Contains(Item.itemkey))
				{
					PlayData.TSavedata.SavedNowItems.Add(Item.itemkey);
				}
			}
			if (Item is Item_Active)
			{
				if (!SaveManager.NowData.unlockList.FoundActive.Contains(Item.itemkey))
				{
					SaveManager.NowData.unlockList.FoundActive.Add(Item.itemkey);
				}
				if (!PlayData.TSavedata.SavedNowItems.Contains(Item.itemkey))
				{
					PlayData.TSavedata.SavedNowItems.Add(Item.itemkey);
				}
			}
		}
	}

	public static void Reward(List<ItemBase> Items)
	{
		UIManager.InstantiateActive(UIManager.inst.RewardUI).GetComponent<InventoryManager>().CreateInven(Items);
		foreach (ItemBase Item in Items)
		{
			if (Item is Item_Equip)
			{
				if (!SaveManager.NowData.unlockList.FoundEquip.Contains(Item.itemkey))
				{
					SaveManager.NowData.unlockList.FoundEquip.Add(Item.itemkey);
				}
				if (Item.itemkey != GDEItemKeys.Item_Equip_ForestSword_0 && Item.itemkey != GDEItemKeys.Item_Equip_ForestSword && !PlayData.TSavedata.SavedNowItems.Contains(Item.itemkey))
				{
					PlayData.TSavedata.SavedNowItems.Add(Item.itemkey);
				}
			}
			if ((Item is Item_Consume || Item is Item_Potions || Item is Item_Scroll || Item is Item_Misc) && !SaveManager.NowData.unlockList.FoundConsumable.Contains(Item.itemkey))
			{
				SaveManager.NowData.unlockList.FoundConsumable.Add(Item.itemkey);
			}
			if (Item is Item_Passive)
			{
				if (!SaveManager.NowData.unlockList.FoundPassive.Contains(Item.itemkey))
				{
					SaveManager.NowData.unlockList.FoundPassive.Add(Item.itemkey);
				}
				if (!PlayData.TSavedata.SavedNowItems.Contains(Item.itemkey))
				{
					PlayData.TSavedata.SavedNowItems.Add(Item.itemkey);
				}
			}
			if (Item is Item_Active)
			{
				if (!SaveManager.NowData.unlockList.FoundActive.Contains(Item.itemkey))
				{
					SaveManager.NowData.unlockList.FoundActive.Add(Item.itemkey);
				}
				if (Item.itemkey != GDEItemKeys.Item_Active_LucysNecklace && Item.itemkey != GDEItemKeys.Item_Active_LucysNecklace2 && Item.itemkey != GDEItemKeys.Item_Active_LucysNecklace3 && Item.itemkey != GDEItemKeys.Item_Active_LucysNecklace4 && Item.itemkey != GDEItemKeys.Item_Active_ShadowPriest_Thurible && !PlayData.TSavedata.SavedNowItems.Contains(Item.itemkey))
				{
					PlayData.TSavedata.SavedNowItems.Add(Item.itemkey);
				}
			}
		}
	}

	public static void Reward(ItemBase Item)
	{
		GameObject obj = UIManager.InstantiateActive(UIManager.inst.RewardUI);
		List<ItemBase> items = new List<ItemBase> { Item };
		obj.GetComponent<InventoryManager>().CreateInven(items);
		if (Item is Item_Equip)
		{
			if (!SaveManager.NowData.unlockList.FoundEquip.Contains(Item.itemkey))
			{
				SaveManager.NowData.unlockList.FoundEquip.Add(Item.itemkey);
			}
			if (Item.itemkey != GDEItemKeys.Item_Equip_ForestSword_0 && Item.itemkey != GDEItemKeys.Item_Equip_ForestSword && !PlayData.TSavedata.SavedNowItems.Contains(Item.itemkey))
			{
				PlayData.TSavedata.SavedNowItems.Add(Item.itemkey);
			}
		}
		if ((Item is Item_Consume || Item is Item_Potions || Item is Item_Scroll || Item is Item_Misc) && !SaveManager.NowData.unlockList.FoundConsumable.Contains(Item.itemkey))
		{
			SaveManager.NowData.unlockList.FoundConsumable.Add(Item.itemkey);
		}
		if (Item is Item_Passive)
		{
			if (!SaveManager.NowData.unlockList.FoundPassive.Contains(Item.itemkey))
			{
				SaveManager.NowData.unlockList.FoundPassive.Add(Item.itemkey);
			}
			if (!PlayData.TSavedata.SavedNowItems.Contains(Item.itemkey))
			{
				PlayData.TSavedata.SavedNowItems.Add(Item.itemkey);
			}
		}
		if (Item is Item_Active)
		{
			if (!SaveManager.NowData.unlockList.FoundActive.Contains(Item.itemkey))
			{
				SaveManager.NowData.unlockList.FoundActive.Add(Item.itemkey);
			}
			if (Item.itemkey != GDEItemKeys.Item_Active_LucysNecklace && Item.itemkey != GDEItemKeys.Item_Active_LucysNecklace2 && Item.itemkey != GDEItemKeys.Item_Active_LucysNecklace3 && Item.itemkey != GDEItemKeys.Item_Active_LucysNecklace4 && Item.itemkey != GDEItemKeys.Item_Active_ShadowPriest_Thurible && !PlayData.TSavedata.SavedNowItems.Contains(Item.itemkey))
			{
				PlayData.TSavedata.SavedNowItems.Add(Item.itemkey);
			}
		}
	}

	public static void Reward(string rewardkey)
	{
		Reward(RewardKey(rewardkey));
	}

	public static List<ItemBase> RewardKey(string rewardkey, bool isExtended = false)
	{
		if (rewardkey == "")
		{
			return new List<ItemBase>();
		}
		System.Random random = new System.Random(RandomManager.RandomInt(rewardkey, 0, int.MaxValue));
		GDERewardData gDERewardData = new GDERewardData(rewardkey);
		List<ItemBase> list = new List<ItemBase>();
		int num = random.Next((int)gDERewardData.ItemNum.x, (int)gDERewardData.ItemNum.y + 1);
		List<string> list2 = new List<string>();
		for (int i = 0; i < Enum.GetNames(typeof(ITEMTYPE)).Length; i++)
		{
			list2.Add(Enum.GetNames(typeof(ITEMTYPE))[i]);
		}
		Dictionary<string, object> dictionary = gDERewardData.SaveToDict();
		for (int j = 0; j < num; j++)
		{
			int num2 = 300;
			while (true)
			{
				num2--;
				if (num2 <= 0)
				{
					break;
				}
				string text = list2[random.Next(0, list2.Count)];
				bool flag = false;
				foreach (KeyValuePair<string, object> item in dictionary)
				{
					if (!(item.Key == text))
					{
						continue;
					}
					if (item.Value is Dictionary<string, object>)
					{
						Dictionary<string, object> dictionary2 = (Dictionary<string, object>)item.Value;
						Vector3 vector = new Vector3
						{
							x = (float)dictionary2["x"],
							y = (float)dictionary2["y"],
							z = (float)dictionary2["z"]
						};
						if ((float)random.Next(0, 100) < vector.z)
						{
							string key = null;
							switch (item.Key)
							{
							case "Gold":
								key = GDEItemKeys.Item_Misc_Gold;
								break;
							case "Soul":
								key = GDEItemKeys.Item_Misc_Soul;
								break;
							case "Heal":
								key = GDEItemKeys.Item_Consume_Bread;
								break;
							case "TimeMoney":
								key = GDEItemKeys.Item_Misc_TimeMoney;
								break;
							case "ItemKey":
								key = GDEItemKeys.Item_Misc_Item_Key;
								break;
							}
							list.Add(ItemBase.GetItem(key, random.Next((int)vector.x, (int)vector.y)));
							flag = true;
						}
						break;
					}
					if (item.Key == "Equip" && gDERewardData.Equip != null)
					{
						int num3 = RandomManager.RandomDropToClass(gDERewardData.Equip, random);
						if (num3 != -1)
						{
							list.Add(ItemBase.GetItem(PlayData.GetEquipRandom(num3)));
							flag = true;
						}
					}
					if (item.Key == "Consume" && gDERewardData.Consume != null)
					{
						int num4 = RandomManager.RandomDropToClass(gDERewardData.Consume, random);
						if (num4 != -1)
						{
							list.Add(ItemBase.GetItem(PlayData.GetConsumeRandom(num4)));
							flag = true;
						}
					}
					if (!(item.Value is int))
					{
						continue;
					}
					if (random.Next(0, 100) >= (int)item.Value)
					{
						break;
					}
					bool flag2 = false;
					string text2 = null;
					switch (item.Key)
					{
					case "Passive":
						text2 = GDESchemaKeys.Item_Passive;
						break;
					case "Active":
						text2 = GDESchemaKeys.Item_Active;
						break;
					case "PublicSkill":
						flag2 = true;
						break;
					case "Potions":
						text2 = GDESchemaKeys.Item_Potions;
						break;
					case "Scroll":
						text2 = GDESchemaKeys.Item_Scroll;
						break;
					}
					if (flag2)
					{
						while (true)
						{
							if (random.Next(0, 100) < 3)
							{
								GDESkillData gDESkillData = PlayData.ALLSKILLLIST.Random(random);
								if (gDESkillData.Category.Key == GDEItemKeys.SkillCategory_LucySkill && gDESkillData.User == "Lucy")
								{
									list.Add(ItemBase.GetItem(gDESkillData));
									break;
								}
							}
							else
							{
								GDESkillData gDESkillData2 = PlayData.ALLSKILLLIST.Random(random);
								if (gDESkillData2.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
								{
									list.Add(ItemBase.GetItem(gDESkillData2));
									break;
								}
							}
						}
					}
					else if (text2 == GDESchemaKeys.Item_Passive)
					{
						list.Add(PlayData.GetPassiveRandom());
					}
					else
					{
						List<string> dataKeys = new List<string>();
						GDEDataManager.GetAllDataKeysBySchema(text2, out dataKeys);
						string text3 = "";
						string key2 = item.Key;
						if (!(key2 == "Potions"))
						{
							if (key2 == "Scroll")
							{
								dataKeys.Add(GDEItemKeys.Item_Scroll_Scroll_Uncurse);
								dataKeys.Add(GDEItemKeys.Item_Scroll_Scroll_Uncurse);
								text3 = RandomClassKey.Scroll;
							}
						}
						else
						{
							dataKeys.Add(GDEItemKeys.Item_Potions_Potion_heal);
							dataKeys.Add(GDEItemKeys.Item_Potions_Potion_heal);
							text3 = RandomClassKey.Potions;
						}
						List<string> dataKeys2 = new List<string>();
						GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Active, out dataKeys2);
						if (PlayData.TSavedata.ActiveList.Count >= dataKeys2.Count)
						{
							PlayData.TSavedata.ActiveList.Clear();
						}
						string text4;
						bool flag3;
						do
						{
							text4 = ((!text3.IsNullOrEmpty()) ? dataKeys.Random(text3) : dataKeys.Random());
							flag3 = false;
							if ((text4 == GDEItemKeys.Item_Potions_Potion_Oblivion || text4 == GDEItemKeys.Item_Potions_Potion_Enegy || text4 == GDEItemKeys.Item_Scroll_Scroll_Purification || text4 == GDEItemKeys.Item_Scroll_Scroll_Mapping) && RandomManager.RandomPer(text3, 100, 50))
							{
								flag3 = true;
							}
							foreach (ItemBase item2 in PlayData.ALLITEMLIST)
							{
								if (item2.itemkey == text4 && item2.GetLock)
								{
									flag3 = true;
								}
								if (item2.itemkey == text4 && item2.GetOff)
								{
									flag3 = true;
								}
								if (item2.itemkey == text4 && item2.GetNoDrop)
								{
									flag3 = true;
								}
								if (item2.itemkey == text4 && PlayData.TSavedata.StageNum >= 5 && item2 is Item_Passive && (item2 as Item_Passive).MyData.LastAreaNoDrop)
								{
									flag3 = true;
								}
							}
							foreach (string active in PlayData.TSavedata.ActiveList)
							{
								if (active == text4)
								{
									flag3 = true;
								}
							}
						}
						while (flag3);
						key2 = item.Key;
						if (key2 == "Active")
						{
							PlayData.TSavedata.ActiveList.Add(text4);
						}
						list.Add(ItemBase.GetItem(text4));
					}
					flag = true;
					break;
				}
				if (flag)
				{
					switch (text)
					{
					case "Passive":
					case "Active":
					case "Equip":
						list2.Remove("Passive");
						list2.Remove("Active");
						list2.Remove("Equip");
						break;
					default:
						list2.Remove(text);
						break;
					}
					break;
				}
			}
		}
		if (gDERewardData.Item_Consume != null)
		{
			foreach (GDEItem_ConsumeData item3 in gDERewardData.Item_Consume)
			{
				list.Add(ItemBase.GetItem(item3.Key));
			}
		}
		if (gDERewardData.Item_Equip != null)
		{
			foreach (GDEItem_EquipData item4 in gDERewardData.Item_Equip)
			{
				list.Add(ItemBase.GetItem(item4.Key));
			}
		}
		if (gDERewardData.Item_Passive != null)
		{
			foreach (GDEItem_PassiveData item5 in gDERewardData.Item_Passive)
			{
				list.Add(ItemBase.GetItem(item5.Key));
			}
		}
		if (!Misc.NullCheck(gDERewardData.Item_PublicSkill))
		{
			list.Add(ItemBase.GetItem(gDERewardData.Item_PublicSkill));
		}
		foreach (ItemBase item6 in list)
		{
			if (!(item6 is Item_Equip))
			{
				continue;
			}
			bool flag4 = false;
			if (PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_SurgeStone) != null)
			{
				flag4 = true;
			}
			int num5 = 17;
			if (flag4)
			{
				num5 = 60;
			}
			if (!(item6.itemkey != GDEItemKeys.Item_Equip_RabbitMask))
			{
				continue;
			}
			if (random.Next(0, 100) < num5)
			{
				new Item_Equip();
				ItemEnchant.RandomEnchant(item6 as Item_Equip);
				if (flag4)
				{
					(PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_SurgeStone).ItemScript as PassiveItemBase).ShinyEffect();
				}
			}
			if (flag4 || !(item6.itemkey != GDEItemKeys.Item_Equip_EndlessScroll))
			{
				continue;
			}
			if (SaveManager.Difficalty == 2)
			{
				if (random.Next(0, 100) < 14)
				{
					new Item_Equip();
					Item_Equip obj = item6 as Item_Equip;
					obj.Curse = EquipCurse.RandomCurse(obj);
				}
			}
			else if (SaveManager.NowData.storydata.MainStoryProgress != 0 && random.Next(0, 100) < 6)
			{
				new Item_Equip();
				Item_Equip obj2 = item6 as Item_Equip;
				obj2.Curse = EquipCurse.RandomCurse(obj2);
			}
		}
		if (!isExtended && gDERewardData.Reward_Extended != null)
		{
			foreach (string item7 in gDERewardData.Reward_Extended)
			{
				list.AddRange(RewardKey(item7, isExtended: true));
			}
		}
		return list;
	}

	public void ChangeMaxInventoryNum(int num, List<string> ExceptItems = null)
	{
		PlayData.TSavedata.MaxinventoryNumPlus += num;
		if (num >= 0)
		{
			return;
		}
		int num2 = num * -1;
		List<ItemBase> list = new List<ItemBase>();
		int num3 = Align.transform.childCount - 1;
		while (num3 >= 0 && num2 > 0)
		{
			Transform child = Align.transform.GetChild(num3);
			ItemSlot component = child.GetComponent<ItemSlot>();
			if (component.Item != null && component.Item.GetComponent<ItemObject>().Item != null && !ExceptItems.Contains(component.Item.GetComponent<ItemObject>().Item.itemkey))
			{
				list.Add(component.Item.GetComponent<ItemObject>().Item);
			}
			if (num3 < PlayData.TSavedata.Inventory.Count)
			{
				PlayData.TSavedata.Inventory.RemoveAt(num3);
			}
			for (int i = 0; i < child.childCount; i++)
			{
				if (child.GetChild(i).GetComponent<ItemObject>() != null)
				{
					UnityEngine.Object.Destroy(child.GetChild(i).gameObject);
				}
			}
			child.SetParent(null);
			UnityEngine.Object.Destroy(child.gameObject);
			num2--;
			num3--;
		}
		list.Reverse();
		ItemUpdateFromInven();
		if (list.Count > 0)
		{
			Reward(list);
		}
	}

	public void SlotClear()
	{
		int num;
		for (num = 0; num < Align.transform.childCount; num++)
		{
			Transform child = Align.transform.GetChild(num);
			child.SetParent(null);
			UnityEngine.Object.Destroy(child.gameObject);
			num--;
		}
	}

	public virtual bool OnDropSlot(ItemBase inputitem)
	{
		if (PassiveOnly)
		{
			if (inputitem is Item_Passive)
			{
				return false;
			}
			return true;
		}
		if (Equip && inputitem is Item_Equip)
		{
			return false;
		}
		if (OutEquip && (inputitem is Item_Equip || inputitem is Item_Passive))
		{
			return false;
		}
		if (!PassiveOnly && !Equip && !ItemView && !OutEquip)
		{
			return false;
		}
		return true;
	}

	public void CreateInven(int SlotNum, bool IsUsePlusIcon = false)
	{
		List<ItemBase> list = new List<ItemBase>();
		for (int i = 0; i < SlotNum; i++)
		{
			list.Add(null);
		}
		CreateInven(list, IsUsePlusIcon);
	}

	public void CreateInven(List<ItemBase> items, bool IsUsePlusIcon = false, bool IsActiveSlot = false)
	{
		ItemPrefeb = (GameObject)Resources.Load("Prefebs/Item");
		SlotPrefeb = (GameObject)Resources.Load("Prefebs/InventorySlot");
		SlotClear();
		for (int i = 0; i < items.Count; i++)
		{
			if (items[i] != null && items[i].MaxStack > 1 && items[i].StackCount > items[i].MaxStack)
			{
				items.Insert(i + 1, ItemBase.GetItem(items[i].itemkey, items[i].StackCount - items[i].MaxStack));
				items[i].StackCount = items[i].MaxStack;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(SlotPrefeb);
			gameObject.transform.SetParent(Align.transform);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.GetComponent<ItemSlot>().Number = i;
			if (NoSlot)
			{
				gameObject.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
				gameObject.GetComponent<ItemSlot>().BarImage.color = new Color(0f, 0f, 0f, 0f);
			}
			if (IsUsePlusIcon)
			{
				gameObject.GetComponent<ItemSlot>().UseSlotPlusIcon = true;
			}
		}
		InventoryItems = items;
	}

	public void ItemUpdateFromInven()
	{
		if (Misc.NullCheck(this))
		{
			return;
		}
		Clear();
		if (InventoryItems == null)
		{
			return;
		}
		if (_BeforeItems == null)
		{
			_BeforeItems = _items;
		}
		for (int i = 0; i < InventoryItems.Count; i++)
		{
			if (InventoryItems[i] != null && i < Align.transform.childCount && Align.transform.GetChild(i) != null)
			{
				GameObject obj = UnityEngine.Object.Instantiate(ItemPrefeb);
				obj.transform.SetParent(Align.transform.GetChild(i).transform);
				obj.transform.localRotation = Quaternion.identity;
				obj.transform.SetAsFirstSibling();
				ItemObject component = obj.GetComponent<ItemObject>();
				component.Item = InventoryItems[i];
				obj.transform.localPosition = Vector3.zero;
				obj.transform.localScale = new Vector3(1f, 1f, 1f);
				component.UpdateIcon();
				component.UpdateOffsets();
				if (!Nomanager)
				{
					InventoryItems[i].MyManager = this;
				}
			}
		}
		_BeforeItems = _items.DeepCopy();
	}

	public void ActiveChargeImageOn()
	{
		int chargeBattleNum = (PartyInventory.Ins.ActiveInven.InventoryItems[0] as Item_Active).Data.ChargeBattleNum;
		_ = (PartyInventory.Ins.ActiveInven.InventoryItems[0] as Item_Active).ChargeLeftBattle;
		PartyInventory.Ins.ActiveChargeLine.SetActive(value: true);
		UIManager.inst.ActiveChargeText.gameObject.SetActive(value: true);
		UIManager.inst.ActiveChargeTextBG.gameObject.SetActive(value: true);
		UIManager.inst.ActiveChargeText.text = (PartyInventory.Ins.ActiveInven.InventoryItems[0] as Item_Active).ChargeNow.ToString();
		for (int i = 0; i < PartyInventory.Ins.ActiveChargeAlign.childCount; i++)
		{
			UnityEngine.Object.Destroy(PartyInventory.Ins.ActiveChargeAlign.GetChild(i).gameObject);
		}
		if (PartyInventory.Ins.ActiveCharges.Count > 0)
		{
			PartyInventory.Ins.ActiveCharges.Clear();
		}
		PartyInventory.Ins.ActiveChargeLine.GetComponent<Image>().enabled = true;
		for (int j = 0; j < chargeBattleNum; j++)
		{
			GameObject item = UnityEngine.Object.Instantiate(PartyInventory.Ins.ActiveChargeImage, PartyInventory.Ins.ActiveChargeAlign);
			PartyInventory.Ins.ActiveCharges.Add(item);
		}
		for (int k = 0; k < PartyInventory.Ins.ActiveCharges.Count; k++)
		{
			PartyInventory.Ins.ActiveCharges[k].GetComponent<Image>().color = Color.Lerp(Misc.HexColor("B3CFDD"), Misc.HexColor("5661B2"), (float)k / (float)chargeBattleNum);
		}
	}

	public void ActiveChargeImageOff()
	{
		for (int i = 0; i < PartyInventory.Ins.ActiveChargeAlign.childCount; i++)
		{
			UnityEngine.Object.Destroy(PartyInventory.Ins.ActiveChargeAlign.GetChild(i).gameObject);
		}
		PartyInventory.Ins.ActiveChargeLine.SetActive(value: false);
		if (UIManager.inst != null)
		{
			UIManager.inst.ActiveChargeTextBG.gameObject.SetActive(value: false);
			UIManager.inst.ActiveChargeText.gameObject.SetActive(value: false);
		}
	}

	public void ActiveChargeUpdate(Item_Active active)
	{
		int chargeBattleNum = active.Data.ChargeBattleNum;
		int num = chargeBattleNum - active.ChargeLeftBattle;
		if (num >= chargeBattleNum && active.ChargeNow != active.ChargeMax)
		{
			StartCoroutine(ActiveChargeUpdateCo(active));
			return;
		}
		PartyInventory.Ins.ActiveChargeLine.GetComponent<Image>().enabled = true;
		foreach (GameObject activeCharge in PartyInventory.Ins.ActiveCharges)
		{
			float r = activeCharge.GetComponent<Image>().color.r;
			float g = activeCharge.GetComponent<Image>().color.g;
			float b = activeCharge.GetComponent<Image>().color.b;
			activeCharge.GetComponent<Image>().color = new Color(r, g, b, 0f);
			activeCharge.GetComponent<_2dxFX_Shiny_Reflect>().enabled = false;
		}
		for (int i = 0; i < num; i++)
		{
			PartyInventory.Ins.ActiveCharges[i].GetComponent<Image>().color = Color.Lerp(Misc.HexColor("B3CFDD"), Misc.HexColor("5661B2"), (float)i / (float)chargeBattleNum);
		}
	}

	private IEnumerator ActiveChargeUpdateCo(Item_Active active)
	{
		int chargeBattleNum = active.Data.ChargeBattleNum;
		int num = chargeBattleNum - active.ChargeLeftBattle;
		for (int i = 0; i < num; i++)
		{
			PartyInventory.Ins.ActiveCharges[i].GetComponent<Image>().color = Color.Lerp(Misc.HexColor("B3CFDD"), Misc.HexColor("5661B2"), (float)i / (float)chargeBattleNum);
		}
		foreach (GameObject activeCharge in PartyInventory.Ins.ActiveCharges)
		{
			activeCharge.GetComponent<_2dxFX_Shiny_Reflect>().enabled = true;
		}
		yield return new WaitForSeconds(1f);
		if (active.ChargeNow != active.ChargeMax)
		{
			for (int j = 0; j < (PartyInventory.Ins.ActiveInven.InventoryItems[0] as Item_Active).Data.ChargeBattleNum; j++)
			{
				PartyInventory.Ins.ActiveCharges[j].GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
			}
		}
		foreach (GameObject activeCharge2 in PartyInventory.Ins.ActiveCharges)
		{
			activeCharge2.GetComponent<_2dxFX_Shiny_Reflect>().enabled = false;
		}
	}

	public virtual bool AddNewItem(int ItemNum, ItemBase Item)
	{
		if (ItemNum < InventoryItems.Count)
		{
			InventoryItems[ItemNum] = Item;
		}
		else
		{
			Reward(Item);
		}
		ItemUpdateFromInven();
		return true;
	}

	public bool AddNewItem(string key)
	{
		return AddNewItem(ItemBase.GetItem(key));
	}

	public void ItemADView(ItemBase Item, int num, Transform tr)
	{
		GameObject gameObject = Misc.UIInst(PartyInventory.Ins.ItemAdView, tr);
		gameObject.GetComponent<ItemADView>().Input(Item.GetSprite, num);
		gameObject.SetActive(value: true);
		gameObject.transform.SetParent(base.transform);
		if (Item is Item_Equip)
		{
			gameObject.transform.localPosition += new Vector3(0f, -50f);
		}
	}

	public void ItemADView(Sprite ItemIcon, int num, Transform tr)
	{
		GameObject obj = Misc.UIInst(PartyInventory.Ins.ItemAdView, tr);
		obj.GetComponent<ItemADView>().Input(ItemIcon, num);
		obj.SetActive(value: true);
		obj.transform.SetParent(base.transform);
	}

	public virtual bool AddNewItem(ItemBase Item)
	{
		if (PartyInventory.InvenM == this)
		{
			if (Item.itemkey == GDEItemKeys.Item_Misc_Record_1)
			{
				FieldSystem.instance.Playercontrol.CAni.Play("Player_GetRecord", 1);
				UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.ProjectProgress_Key);
			}
			if (Item.itemkey == GDEItemKeys.Item_Misc_Record_2)
			{
				FieldSystem.instance.Playercontrol.CAni.Play("Player_GetRecord", 1);
				UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.Project2_Key);
			}
			if (Item.itemkey == GDEItemKeys.Item_Misc_Record_3)
			{
				FieldSystem.instance.Playercontrol.CAni.Play("Player_GetRecord", 1);
				UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.WarmDay_Key);
			}
			if (Item.itemkey == GDEItemKeys.Item_Misc_Record_4)
			{
				FieldSystem.instance.Playercontrol.CAni.Play("Player_GetRecord", 1);
				UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.With66as7JWI_Key);
			}
			if (Item.itemkey == GDEItemKeys.Item_Misc_Record_5)
			{
				FieldSystem.instance.Playercontrol.CAni.Play("Player_GetRecord", 1);
				UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.OldPicture_Key);
			}
			if (Item.itemkey == GDEItemKeys.Item_Misc_Record_6)
			{
				FieldSystem.instance.Playercontrol.CAni.Play("Player_GetRecord", 1);
				UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.LucyDiary_Key);
			}
			if (Item.itemkey == GDEItemKeys.Item_Misc_Record_7)
			{
				FieldSystem.instance.Playercontrol.CAni.Play("Player_GetRecord", 1);
				UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.Betrayal_Key);
			}
			if (Item.itemkey == GDEItemKeys.Item_Misc_Record_8)
			{
				FieldSystem.instance.Playercontrol.CAni.Play("Player_GetRecord", 1);
				UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.OldDiary_Key);
			}
			if (Item.itemkey == GDEItemKeys.Item_Misc_Record_9)
			{
				FieldSystem.instance.Playercontrol.CAni.Play("Player_GetRecord", 1);
				UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.News_Key);
			}
			if (Item.itemkey == GDEItemKeys.Item_Misc_VoiceRecording_0 || Item.itemkey == GDEItemKeys.Item_Misc_Record_1 || Item.itemkey == GDEItemKeys.Item_Misc_Record_2 || Item.itemkey == GDEItemKeys.Item_Misc_Record_3 || Item.itemkey == GDEItemKeys.Item_Misc_Record_4 || Item.itemkey == GDEItemKeys.Item_Misc_Record_5 || Item.itemkey == GDEItemKeys.Item_Misc_Record_6 || Item.itemkey == GDEItemKeys.Item_Misc_Record_7 || Item.itemkey == GDEItemKeys.Item_Misc_Record_8 || Item.itemkey == GDEItemKeys.Item_Misc_Record_9)
			{
				if (SaveManager.NowData.unlockList.UnlockRecord.Count >= 5)
				{
					UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_SilverStein, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_SilverStein, igdifficulty: true, character: true);
				}
				return true;
			}
			if (Item.itemkey == GDEItemKeys.Item_Misc_BlackironMoru)
			{
				PlayData.TSavedata.CampAnvilPlus = true;
				return true;
			}
			if (Item.itemkey == GDEItemKeys.Item_Misc_ArtifactPlusInven)
			{
				PlayData.TSavedata.Passive_Itembase.Add(null);
				PlayData.TSavedata.Passive_Itembase.Add(null);
				PlayData.TSavedata.ArkPassivePlus += 2;
				PlayData.TSavedata.ArkKeyOn = true;
				return true;
			}
			if (Item.itemkey == GDEItemKeys.Item_Misc_Gold)
			{
				PlayData.Gold += Item.StackCount;
				return true;
			}
			if (Item.itemkey == GDEItemKeys.Item_Misc_Soul)
			{
				PlayData.Soul += Item.StackCount;
				return true;
			}
			if (Item.itemkey == GDEItemKeys.Item_Misc_TimeMoney)
			{
				SaveManager.NowData.TimeMoney += Item.StackCount;
				SaveManager.savemanager.Save();
				return true;
			}
		}
		else if (Item.itemkey == GDEItemKeys.Item_Active_LucysNecklace)
		{
			return false;
		}
		if (FullStackItemAdd(Item))
		{
			return true;
		}
		for (int i = 0; i < InventoryItems.Count; i++)
		{
			if (InventoryItems[i] == null)
			{
				AddNewItem(i, Item);
				ItemUpdateFromInven();
				return true;
			}
		}
		ItemUpdateFromInven();
		return false;
	}

	public virtual void DragItem(int ItemNum)
	{
		InventoryItems[ItemNum] = null;
	}

	public virtual void DelItem(int ItemNum)
	{
		DragItem(ItemNum);
		ItemUpdateFromInven();
	}

	public virtual void DelItemStack(int ItemNum)
	{
		InventoryItems[ItemNum].StackCount--;
		if (InventoryItems[ItemNum].StackCount <= 0)
		{
			DragItem(ItemNum);
		}
		ItemUpdateFromInven();
	}

	public void DelItem(ItemBase Item)
	{
		for (int i = 0; i < InventoryItems.Count; i++)
		{
			if (InventoryItems[i] == Item)
			{
				DelItem(i);
				break;
			}
		}
	}

	public void DelItem(ItemBase Item, int num)
	{
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < InventoryItems.Count; j++)
			{
				if (InventoryItems[j] == Item)
				{
					DelItemStack(j);
					break;
				}
			}
		}
	}

	public void DelItem(string key, int num)
	{
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < InventoryItems.Count; j++)
			{
				if (InventoryItems[j] != null && InventoryItems[j].itemkey == key)
				{
					InventoryItems[j].StackCount--;
					if (InventoryItems[j].StackCount <= 0)
					{
						DragItem(j);
					}
					ItemUpdateFromInven();
					break;
				}
			}
		}
	}

	public void UseItem(InventoryManager IM, int ItemNum)
	{
		if (!Misc.NullCheck(IM))
		{
			IM.InventoryItems[ItemNum].StackCount--;
			if (IM.InventoryItems[ItemNum].StackCount <= 0)
			{
				IM.InventoryItems[ItemNum] = null;
			}
			IM.ItemUpdateFromInven();
		}
	}

	public void UseItem(ItemBase DelItem)
	{
		if (DelItem == null)
		{
			return;
		}
		if (DelItem is Item_Active)
		{
			Item_Active item_Active = DelItem as Item_Active;
			if (!item_Active.Data.Special && item_Active.ChargeNow == item_Active.ChargeMax)
			{
				foreach (GameObject activeCharge in PartyInventory.Ins.ActiveCharges)
				{
					float r = activeCharge.GetComponent<Image>().color.r;
					float g = activeCharge.GetComponent<Image>().color.g;
					float b = activeCharge.GetComponent<Image>().color.b;
					activeCharge.GetComponent<Image>().color = new Color(r, g, b, 0f);
					activeCharge.GetComponent<_2dxFX_Shiny_Reflect>().enabled = false;
				}
			}
			item_Active.ChargeNow--;
			if (!item_Active.Data.Special)
			{
				UIManager.inst.ActiveChargeText.gameObject.SetActive(value: true);
				UIManager.inst.ActiveChargeTextBG.gameObject.SetActive(value: true);
				UIManager.inst.ActiveChargeText.text = item_Active.ChargeNow.ToString();
			}
		}
		if (!DelItem.Consume)
		{
			return;
		}
		for (int i = 0; i < DelItem.MyManager.InventoryItems.Count; i++)
		{
			if (DelItem.MyManager.InventoryItems[i] == DelItem)
			{
				UseItem(DelItem.MyManager, i);
			}
		}
	}

	public bool FullStackItemAdd(ItemBase Item)
	{
		foreach (ItemBase inventoryItem in InventoryItems)
		{
			if (inventoryItem == null || !(inventoryItem.itemkey == Item.itemkey) || inventoryItem.MaxStack <= 1 || inventoryItem.StackCount >= inventoryItem.MaxStack)
			{
				continue;
			}
			inventoryItem.StackCount += Item.StackCount;
			if (inventoryItem.StackCount > inventoryItem.MaxStack)
			{
				int num = inventoryItem.StackCount - inventoryItem.MaxStack;
				inventoryItem.StackCount = inventoryItem.MaxStack;
				if (!AddNewItem(ItemBase.GetItem(Item.itemkey, num)))
				{
					Item.StackCount = num;
					return false;
				}
			}
			ItemUpdateFromInven();
			return true;
		}
		return false;
	}

	public void Clear()
	{
		for (int i = 0; i < Align.transform.childCount; i++)
		{
			Align.transform.GetChild(i).GetComponent<ItemSlot>().MyManager = this;
			for (int j = 0; j < Align.transform.GetChild(i).childCount; j++)
			{
				if (Align.transform.GetChild(i).GetChild(j).GetComponent<ItemObject>() != null)
				{
					UnityEngine.Object.Destroy(Align.transform.GetChild(i).GetChild(j).gameObject);
				}
			}
		}
	}

	public void ItemStatUpdate()
	{
		for (int i = 0; i < Align.transform.childCount; i++)
		{
			if (Align.transform.GetChild(i).GetComponent<ItemSlot>().Item != null)
			{
				Align.transform.GetChild(i).GetComponent<ItemSlot>().Item.GetComponent<ItemObject>().UpdateIcon();
			}
		}
	}

	public void Destroy()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public bool ToInventoryBool()
	{
		for (int i = 0; i < InventoryItems.Count; i++)
		{
			if (InventoryItems[i] != null && PartyInventory.InvenM.AddNewItem(InventoryItems[i]))
			{
				MasterAudio.PlaySound("SE_ItemAllGet");
				DelItem(i);
			}
		}
		if (Misc.NullCheck(this))
		{
			return true;
		}
		bool flag = false;
		for (int j = 0; j < InventoryItems.Count; j++)
		{
			if (InventoryItems[j] != null)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			Destroy();
			return true;
		}
		return false;
	}

	public void ToInventory()
	{
		ToInventory(DestroyManager: true, NoSound: false);
	}

	public void ToInventory(bool DestroyManager, bool NoSound)
	{
		for (int i = 0; i < InventoryItems.Count; i++)
		{
			if (InventoryItems[i] != null)
			{
				if (InventoryItems[i] is Item_Equip && !SaveManager.NowData.unlockList.FoundEquip.Contains(InventoryItems[i].itemkey))
				{
					SaveManager.NowData.unlockList.FoundEquip.Add(InventoryItems[i].itemkey);
				}
				if (InventoryItems[i] is Item_Passive && !SaveManager.NowData.unlockList.FoundPassive.Contains(InventoryItems[i].itemkey))
				{
					SaveManager.NowData.unlockList.FoundPassive.Add(InventoryItems[i].itemkey);
				}
				if ((InventoryItems[i] is Item_Consume || InventoryItems[i] is Item_Potions || InventoryItems[i] is Item_Scroll || InventoryItems[i] is Item_Misc) && !SaveManager.NowData.unlockList.FoundConsumable.Contains(InventoryItems[i].itemkey))
				{
					SaveManager.NowData.unlockList.FoundConsumable.Add(InventoryItems[i].itemkey);
				}
				if (InventoryItems[i] is Item_Active && !SaveManager.NowData.unlockList.FoundActive.Contains(InventoryItems[i].itemkey))
				{
					SaveManager.NowData.unlockList.FoundActive.Add(InventoryItems[i].itemkey);
				}
				if (PartyInventory.InvenM.AddNewItem(InventoryItems[i]) && !NoSound)
				{
					MasterAudio.PlaySound("SE_ItemAllGet");
					DelItem(i);
				}
				if (NoSound)
				{
					DelItem(i);
				}
			}
		}
		if (Misc.NullCheck(this) || !DestroyManager)
		{
			return;
		}
		bool flag = false;
		for (int j = 0; j < InventoryItems.Count; j++)
		{
			if (InventoryItems[j] != null)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			Destroy();
		}
		else
		{
			EffectView.SimpleTextout(new Vector2(0f, 0f), ScriptLocalization.UI_Tooltip.InventoryFull, Localposition: true, 0.6f);
		}
	}

	public int FindItem(string Key)
	{
		int num = 0;
		for (int i = 0; i < InventoryItems.Count; i++)
		{
			if (InventoryItems[i] != null && InventoryItems[i].itemkey == Key)
			{
				num += InventoryItems[i].StackCount;
			}
		}
		return num;
	}

	public ItemBase ReturnItem(string Key)
	{
		for (int i = 0; i < InventoryItems.Count; i++)
		{
			if (InventoryItems[i] != null && InventoryItems[i].itemkey == Key)
			{
				return InventoryItems[i];
			}
		}
		return null;
	}

	public bool FindActive()
	{
		for (int i = 0; i < InventoryItems.Count; i++)
		{
			if (InventoryItems[i] != null && (InventoryItems[i] is Item_Active || InventoryItems[i] is Item_Consume))
			{
				return true;
			}
		}
		return false;
	}
}
