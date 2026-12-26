using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GreedEventWindow : InventoryManager
{
	public SelectButtons ButtonsUI;

	public EventObject Eventobj;

	private Greed Main;

	public Button InputBtn;

	public TextMeshProUGUI InputText;

	public void Init(EventObject Evo, Greed MainGreed)
	{
		List<ItemBase> list = new List<ItemBase>();
		list.Add(null);
		CreateInven(list);
		Main = MainGreed;
		Eventobj = Evo;
		List<ButtonData> list2 = new List<ButtonData>();
		ButtonData buttonData = new ButtonData();
		buttonData.Text = ScriptLocalization.UI_Field_Object_Greed.PutItem;
		buttonData.NoDelete = true;
		buttonData.call = delegate
		{
			B1Fuc();
		};
		ButtonData buttonData2 = new ButtonData();
		buttonData2.Text = ScriptLocalization.UI_Field_Object.Leave;
		buttonData2.call = delegate
		{
			ESC();
		};
		list2.Add(buttonData);
		list2.Add(buttonData2);
		FieldSystem.instance.ShareAllyWindowEquipOn();
		ButtonsUI.Init(list2);
	}

	public void ESC()
	{
		Eventobj.ReturnMap();
		if (base.InventoryItems[0] != null && !ToInventoryBool())
		{
			InventoryManager.Reward(base.InventoryItems);
		}
		FieldSystem.instance.ShareAllyWindowOff();
		Object.Destroy(base.gameObject);
	}

	private void FixedUpdate()
	{
		if (FindItem(GDEItemKeys.Item_Consume_Bread) == 0)
		{
			ButtonsUI.Buttons[0].mybtn.interactable = false;
			ButtonsUI.Buttons[0].Text.color = Color.gray;
			InputBtn.interactable = false;
		}
		else
		{
			ButtonsUI.Buttons[0].mybtn.interactable = true;
			ButtonsUI.Buttons[0].Text.color = Color.white;
			InputBtn.interactable = true;
		}
		if (ButtonsUI.Buttons[0] != null && Main.Destroyed)
		{
			ButtonsUI.Buttons[0].mybtn.interactable = false;
			ButtonsUI.Buttons[0].Text.color = Color.gray;
			ButtonsUI.Buttons[0].Text.text = ScriptLocalization.UI_Field_Object_Greed.Destroyed;
			InputBtn.interactable = false;
			InputText.text = ScriptLocalization.UI_Field_Object_Greed.Destroyed;
		}
	}

	public override bool AddNewItem(ItemBase Item)
	{
		if (Item.itemkey != GDEItemKeys.Item_Consume_Bread)
		{
			return false;
		}
		return base.AddNewItem(Item);
	}

	public void B1Fuc()
	{
		FieldSystem.instance.Cancel();
		DelItem(GDEItemKeys.Item_Consume_Bread, 1);
		List<ItemBase> list = new List<ItemBase>();
		if (Misc.RandomPer(100, Main.Fail))
		{
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold));
			InventoryManager.Reward(list);
			return;
		}
		List<int> perList = new List<int> { 10, 16, 7, 12, 8, 7, 8, 16 };
		bool flag = true;
		switch (Misc.RandomListPer(perList))
		{
		case 0:
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Soul, Random.Range(1, 2)));
			Main.DestroyPer += 10;
			break;
		case 1:
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, Random.Range(300, 500)));
			break;
		case 2:
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread, Random.Range(1, 1)));
			break;
		case 3:
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Potions_Potion_heal, 1));
			break;
		case 4:
			InventoryManager.Reward(GDEItemKeys.Reward_Ancient_Chest3);
			flag = false;
			Main.DestroyPer += 25;
			break;
		case 5:
			InventoryManager.Reward(GDEItemKeys.Reward_GetArkPart);
			flag = false;
			Main.DestroyPer = 100;
			break;
		case 6:
			list.Add(ItemBase.GetItem(new GDESkillData(PlayData.LucyRandomSkill())));
			Main.DestroyPer += 25;
			break;
		case 7:
			list.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion));
			list.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetScroll));
			break;
		}
		if (flag)
		{
			InventoryManager.Reward(list);
		}
		if (Misc.RandomPer(100, Main.DestroyPer))
		{
			Main.Destroyed = true;
			Eventobj.Useless();
		}
		Main.DestroyPer += 5;
		if (!Main.First)
		{
			Main.Fail = 25;
			Main.DestroyPer += 20;
			Main.First = true;
		}
	}
}
