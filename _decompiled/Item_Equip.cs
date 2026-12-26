using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using ChronoArkMod;
using Curse;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

[Serializable]
public class Item_Equip : ItemBase
{
	public EquipBase ItemScript = new EquipBase();

	[XmlIgnore]
	public bool UseScriptSnapshot;

	[XmlIgnore]
	public EquipBase ItemScript_Snapshot;

	public ItemEnchant Enchant = new ItemEnchant();

	public EquipCurse Curse = new EquipCurse();

	public bool InitFlag;

	[XmlIgnore]
	public bool _SpecificStatHide;

	[XmlIgnore]
	public GDEItem_EquipData MyData;

	public bool _Isidentify;

	[XmlIgnore]
	public bool SpecificStatHide
	{
		get
		{
			if (UI_CreateItem.SpecificActive || ItemCollection.SpecificActive)
			{
				return _SpecificStatHide;
			}
			return false;
		}
	}

	public override bool IsIdentify
	{
		get
		{
			if (PlayData.TSavedata.Passive_Itembase.Find((ItemBase a) => a != null && a.itemkey == GDEItemKeys.Item_Passive_Librariansjournal) != null)
			{
				_Isidentify = true;
			}
			bool flag = false;
			if (Curse.Name != null && Curse.Name != "")
			{
				flag = true;
			}
			if (Enchant.Name != null && Enchant.Name != "")
			{
				flag = true;
			}
			if (flag)
			{
				return _Isidentify;
			}
			return true;
		}
	}

	[XmlIgnore]
	public bool IsCurse
	{
		get
		{
			if (MyData.Key == GDEItemKeys.Item_Equip_Sunmoonstarcurse || MyData.Key == GDEItemKeys.Item_Equip_Sunmoonstarcurse_Quest)
			{
				return false;
			}
			if (Curse is Curse_powerfulCurse)
			{
				return false;
			}
			if (Enchant != null && Enchant.CurseEnchant)
			{
				return true;
			}
			if (Curse.Name != null && Curse.Name != "")
			{
				return true;
			}
			return false;
		}
	}

	public override string GetName
	{
		get
		{
			if (_Isidentify && Enchant.Name != null && Enchant.Name != "" && !SpecificStatHide)
			{
				return Enchant.Name + " " + base.GetName;
			}
			return base.GetName;
		}
	}

	public override void IconAdd()
	{
		IconAddAddressable(MyData.image_Path);
	}

	public override void InputInfo(string key)
	{
		equip = true;
		GDEItem_EquipData gDEItem_EquipData = (MyData = new GDEItem_EquipData(key));
		Type type = ModManager.GetType("EItem.", gDEItem_EquipData.Equip_Script);
		if (gDEItem_EquipData.Itemclass.Key == GDEItemKeys.ItemClass_UnCommon)
		{
			ItemClassNum = 1;
		}
		if (gDEItem_EquipData.Itemclass.Key == GDEItemKeys.ItemClass_Rare)
		{
			ItemClassNum = 2;
		}
		if (gDEItem_EquipData.Itemclass.Key == GDEItemKeys.ItemClass_Unique)
		{
			ItemClassNum = 3;
		}
		if (gDEItem_EquipData.Itemclass.Key == GDEItemKeys.ItemClass_Legendary)
		{
			ItemClassNum = 4;
		}
		if (type != null)
		{
			ItemScript = (EquipBase)Activator.CreateInstance(type);
			if (ItemScript != null)
			{
				ItemScript.MyItem = this;
				ItemScript.Init();
			}
			else
			{
				ItemScript = new EquipBase();
				ItemScript.MyItem = this;
				ItemScript.Init();
			}
			if (Mod_StatChangeMod.Main.UseMod)
			{
				Mod_StatChange_Script_Item mod_StatChange_Script_Item = Mod_StatChangeMod.Main.Main.Find((Mod_StatChange_Script_Item a) => a.UseKey == key);
				if (mod_StatChange_Script_Item != null)
				{
					ItemScript.PlusPerStat = mod_StatChange_Script_Item.PlusPerStat;
					ItemScript.PlusStat = mod_StatChange_Script_Item.PlusStat;
				}
			}
			ItemScript.MyItem = this;
			InitFlag = true;
		}
		else
		{
			if (!Mod_StatChangeMod.Main.UseMod)
			{
				return;
			}
			ItemScript = new EquipBase();
			ItemScript.MyItem = this;
			ItemScript.Init();
			if (Mod_StatChangeMod.Main.UseMod)
			{
				Mod_StatChange_Script_Item mod_StatChange_Script_Item2 = Mod_StatChangeMod.Main.Main.Find((Mod_StatChange_Script_Item a) => a.UseKey == key);
				if (mod_StatChange_Script_Item2 != null)
				{
					ItemScript.PlusPerStat = mod_StatChange_Script_Item2.PlusPerStat;
					ItemScript.PlusStat = mod_StatChange_Script_Item2.PlusStat;
				}
			}
			InitFlag = true;
		}
	}

	public override string ToolTip()
	{
		string text = "";
		text = base.ToolTip() + "\n" + ScriptLocalization.System_ItemCategory.Equip;
		string text2 = "";
		bool flag = false;
		if (Curse.Name != null && Curse.Name != "")
		{
			if (_Isidentify)
			{
				text2 = text2 + "\n" + Misc.InputColor(Curse.Name, "FF0000");
			}
			flag = true;
		}
		if (!SpecificStatHide)
		{
			text2 += ItemScript.DescInit();
		}
		if (string.IsNullOrEmpty(ItemScript.PlusTooltipDesc))
		{
			if (GetDescription != "")
			{
				text2 = text2 + "\n" + ItemScript.DescExtended(GetDescription);
			}
		}
		else if (GetDescription != "")
		{
			text2 = text2 + "\n" + ItemScript.DescExtended(GetDescription) + "\n(" + ItemScript.PlusTooltipDesc + ")";
		}
		if (Enchant.Name != null && Enchant.Name != "" && !SpecificStatHide)
		{
			if (_Isidentify)
			{
				text2 = ((!Enchant.CurseEnchant) ? (text2 + "\n" + Misc.InputColor(Enchant.Name + Misc.StatString(Enchant.EnchantData.PlusStat, default(PerStat)), "97D8FFFF")) : (text2 + "\n" + Misc.InputColor(Enchant.Name + Misc.StatString(Enchant.EnchantData.PlusStat, default(PerStat)), "FFDD09")));
			}
			flag = true;
		}
		if (flag && !_Isidentify)
		{
			text2 = text2 + "\n" + Misc.InputColor(ScriptLocalization.System_Item.UnknownEquipNotice, "97D8FFFF");
		}
		bool flag2 = false;
		if (BattleSystem.instance == null)
		{
			flag2 = true;
		}
		string useString = ScriptLocalization.System_Item.Equip_On;
		if (MyManager is CharEquipInven)
		{
			if (IsCurse && Enchant != null && Enchant.CurseEnchant)
			{
				text2 = text2 + "\n" + Misc.InputColor(ScriptLocalization.System_Item.Equip_Cantall, "FF0000");
			}
			else if (IsCurse)
			{
				text2 = text2 + "\n" + Misc.InputColor(ScriptLocalization.System_Item.Equip_Cant, "FF0000");
			}
			useString = ScriptLocalization.System_Item.Equip_Off;
		}
		if (!IsCurse || !(MyManager is CharEquipInven))
		{
			text2 = text2 + PriceTooltip(Price()) + UseRemoveString(!flag2, useString);
		}
		return text + text2;
	}

	public override int Price()
	{
		return ItemClassNum switch
		{
			0 => 600, 
			1 => 800, 
			2 => 1200, 
			3 => 1700, 
			4 => 2100, 
			_ => 1000, 
		};
	}

	public void RightClick()
	{
		if (MyManager is CharEquipInven)
		{
			if (IsCurse)
			{
				return;
			}
			InventoryManager myManager = MyManager;
			if (!PartyInventory.InvenM.AddNewItem(this))
			{
				return;
			}
			myManager.DelItem(this);
			if (FieldSystem.instance != null)
			{
				foreach (AllyWindow item2 in FieldSystem.instance.PartyWindow)
				{
					item2.EquipUpdate();
				}
			}
			GameObject[] array = GameObject.FindGameObjectsWithTag("MainCharEquipInven");
			foreach (GameObject gameObject in array)
			{
				if (gameObject.GetComponent<CharEquipInven>().Info != null)
				{
					gameObject.GetComponent<CharEquipInven>().CreateInven(gameObject.GetComponent<CharEquipInven>().Info.Equip);
				}
			}
			return;
		}
		List<ButtonData> list = new List<ButtonData>();
		GameObject gameObject2 = UIManager.InstantiateActive(UIManager.inst.SelectButtons);
		Camera worldCamera = GameObject.FindGameObjectWithTag("MainUICanvas").GetComponent<Canvas>().worldCamera;
		gameObject2.transform.position = worldCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0f));
		gameObject2.transform.localPosition = new Vector3(gameObject2.transform.localPosition.x, gameObject2.transform.localPosition.y, 0f);
		int num = 0;
		foreach (CharEquipInven i2 in PlayData.CharEquips)
		{
			ButtonData buttonData = new ButtonData
			{
				call = delegate
				{
					InventoryManager myManager2 = MyManager;
					if (i2.AddNewItem(this))
					{
						myManager2.DelItem(this);
					}
					else
					{
						if ((i2.InventoryItems[0] as Item_Equip).IsCurse)
						{
							return;
						}
						ItemBase item = i2.InventoryItems[0];
						i2.DelItem(0);
						i2.AddNewItem(this);
						myManager2.DelItem(this);
						myManager2.AddNewItem(item);
					}
					GameObject[] array2 = GameObject.FindGameObjectsWithTag("MainCharEquipInven");
					foreach (GameObject gameObject3 in array2)
					{
						if (gameObject3.GetComponent<CharEquipInven>().Info != null)
						{
							gameObject3.GetComponent<CharEquipInven>().CreateInven(gameObject3.GetComponent<CharEquipInven>().Info.Equip);
						}
					}
					if (FieldSystem.instance != null)
					{
						foreach (AllyWindow item3 in FieldSystem.instance.PartyWindow)
						{
							item3.EquipUpdate();
						}
					}
				}
			};
			if (i2.OnDropSlot(this))
			{
				buttonData.interact = false;
			}
			else
			{
				buttonData.interact = true;
			}
			buttonData.Text = ScriptLocalization.System_Item.Equip_On + " : " + PlayData.TSavedata.Party[num].Name;
			list.Add(buttonData);
			num++;
		}
		ButtonData buttonData2 = new ButtonData();
		buttonData2.Text = ScriptLocalization.UI.Cancel;
		list.Add(buttonData2);
		gameObject2.GetComponent<SelectButtons>().Init(list);
	}

	public void PadClick()
	{
		if (MyManager is CharEquipInven)
		{
			if (IsCurse)
			{
				return;
			}
			InventoryManager myManager = MyManager;
			if (!PartyInventory.InvenM.AddNewItem(this))
			{
				return;
			}
			myManager.DelItem(this);
			if (FieldSystem.instance != null)
			{
				foreach (AllyWindow item2 in FieldSystem.instance.PartyWindow)
				{
					item2.EquipUpdate();
				}
			}
			GameObject[] array = GameObject.FindGameObjectsWithTag("MainCharEquipInven");
			foreach (GameObject gameObject in array)
			{
				if (gameObject.GetComponent<CharEquipInven>().Info != null)
				{
					gameObject.GetComponent<CharEquipInven>().CreateInven(gameObject.GetComponent<CharEquipInven>().Info.Equip);
				}
			}
			return;
		}
		List<ButtonData> list = new List<ButtonData>();
		GameObject gameObject2 = UIManager.InstantiateActive(UIManager.inst.SelectButtons);
		if (MyManager == PartyInventory.InvenM)
		{
			int index = 18;
			for (int j = 0; j < PartyInventory.InvenM.InventoryItems.Count; j++)
			{
				if (PartyInventory.InvenM.InventoryItems[j] == this)
				{
					index = j;
				}
			}
			gameObject2.transform.position = PartyInventory.InvenM.Align.transform.GetChild(index).position;
		}
		else
		{
			gameObject2.transform.position = MyManager.Align.transform.GetChild(0).position;
		}
		gameObject2.transform.localPosition = new Vector3(gameObject2.transform.localPosition.x, gameObject2.transform.localPosition.y, 0f);
		int num = 0;
		foreach (CharEquipInven i2 in PlayData.CharEquips)
		{
			ButtonData buttonData = new ButtonData
			{
				call = delegate
				{
					InventoryManager myManager2 = MyManager;
					if (i2.AddNewItem(this))
					{
						myManager2.DelItem(this);
					}
					else
					{
						if ((i2.InventoryItems[0] as Item_Equip).IsCurse)
						{
							return;
						}
						ItemBase item = i2.InventoryItems[0];
						i2.DelItem(0);
						i2.AddNewItem(this);
						myManager2.DelItem(this);
						myManager2.AddNewItem(item);
					}
					GameObject[] array2 = GameObject.FindGameObjectsWithTag("MainCharEquipInven");
					foreach (GameObject gameObject3 in array2)
					{
						if (gameObject3.GetComponent<CharEquipInven>().Info != null)
						{
							gameObject3.GetComponent<CharEquipInven>().CreateInven(gameObject3.GetComponent<CharEquipInven>().Info.Equip);
						}
					}
					if (FieldSystem.instance != null)
					{
						foreach (AllyWindow item3 in FieldSystem.instance.PartyWindow)
						{
							item3.EquipUpdate();
						}
					}
				}
			};
			if (i2.OnDropSlot(this))
			{
				buttonData.interact = false;
			}
			else
			{
				buttonData.interact = true;
			}
			buttonData.Text = ScriptLocalization.System_Item.Equip_On + " : " + PlayData.TSavedata.Party[num].Name;
			list.Add(buttonData);
			num++;
		}
		ButtonData buttonData2 = new ButtonData();
		buttonData2.Text = ScriptLocalization.UI.Cancel;
		list.Add(buttonData2);
		gameObject2.GetComponent<SelectButtons>().Init(list);
	}
}
