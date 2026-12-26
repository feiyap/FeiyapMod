using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

public class CombineEvent : InventoryManager
{
	public SelectButtons ButtonsUI;

	public EventObject Eventobj;

	private CombineObject Main;

	public Button InputBtn;

	private void Start()
	{
	}

	private void Update()
	{
		if (FindItem(GDEItemKeys.Item_Active_LucysNecklace) != 0 || FindItem(GDEItemKeys.Item_Active_LucysNecklace2) != 0 || FindItem(GDEItemKeys.Item_Active_LucysNecklace3) != 0 || FindItem(GDEItemKeys.Item_Active_LucysNecklace4) != 0)
		{
			ButtonsUI.Buttons[0].mybtn.interactable = false;
			InputBtn.interactable = false;
		}
		else
		{
			ButtonsUI.Buttons[0].mybtn.interactable = true;
			InputBtn.interactable = true;
		}
	}

	public void Init(EventObject Evo, CombineObject MainEn)
	{
		List<ItemBase> list = new List<ItemBase>();
		list.Add(null);
		CreateInven(list);
		Main = MainEn;
		Eventobj = Evo;
		List<ButtonData> list2 = new List<ButtonData>();
		ButtonData buttonData = new ButtonData();
		buttonData.Text = ScriptLocalization.UI_Field_Object_Combine.PutItem;
		buttonData.NoDelete = true;
		buttonData.call = delegate
		{
			InputItem();
		};
		ButtonData buttonData2 = new ButtonData();
		buttonData2.Text = ScriptLocalization.UI_Field_Object.Leave;
		buttonData2.call = delegate
		{
			ESC();
		};
		list2.Add(buttonData);
		list2.Add(buttonData2);
		ButtonsUI.Init(list2);
		FieldSystem.instance.ShareAllyWindowEquipOn();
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

	public void InputItem()
	{
		if (base.InventoryItems[0] != null)
		{
			Main.InputItem(base.InventoryItems[0]);
			DelItemStack(0);
		}
	}
}
