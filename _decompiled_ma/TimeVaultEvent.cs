using System.Collections.Generic;
using DarkTonic.MasterAudio;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TimeVaultEvent : InventoryManager
{
	public SelectButtons ButtonsUI;

	public EventObject Eventobj;

	private TimeVault Main;

	public Button SaveBtn;

	public TextMeshProUGUI SaveText;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Init(EventObject Evo, TimeVault MainEn)
	{
		List<ItemBase> list = new List<ItemBase>();
		list.Add(null);
		CreateInven(list);
		Main = MainEn;
		Eventobj = Evo;
		List<ButtonData> list2 = new List<ButtonData>();
		ButtonData buttonData = new ButtonData();
		buttonData.Text = ScriptLocalization.UI_Field_Object_TimeVault.Enchant;
		buttonData.NoDelete = true;
		buttonData.call = delegate
		{
			SaveItem();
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

	public void FixedUpdate()
	{
		if (PlayData.TSavedata.GameClear)
		{
			ButtonsUI.Buttons[0].mybtn.interactable = false;
			SaveBtn.interactable = false;
		}
		else if (Eventobj.BUseless)
		{
			ButtonsUI.Buttons[0].mybtn.interactable = false;
			SaveBtn.interactable = false;
			ButtonsUI.Buttons[0].Text.text = ScriptLocalization.UI_Field_Object_TimeVault.Used;
			SaveText.text = ScriptLocalization.UI_Field_Object_TimeVault.Used;
		}
		else if (base.InventoryItems[0] is Item_Equip || base.InventoryItems[0] is Item_Passive)
		{
			ButtonsUI.Buttons[0].Text.text = ScriptLocalization.UI_Field_Object_TimeVault.Enchant;
			ButtonsUI.Buttons[0].mybtn.interactable = true;
			SaveBtn.interactable = true;
			SaveText.text = ScriptLocalization.UI_Field_Object_TimeVault.Enchant;
		}
		else
		{
			ButtonsUI.Buttons[0].mybtn.interactable = false;
			SaveBtn.interactable = false;
		}
	}

	public void SaveItem()
	{
		InventoryManager.Reward(base.InventoryItems[0]);
		SaveManager.NowData.SaveedKey = base.InventoryItems[0].itemkey;
		ItemView = true;
		Eventobj.Useless();
		Eventobj.ChainUse();
		MasterAudio.PlaySound("Enchent");
		Align.GetComponentInChildren<ItemSlot>().GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
	}

	public void ESC()
	{
		Eventobj.ReturnMap();
		if (!Eventobj.BUseless && base.InventoryItems[0] != null && !ToInventoryBool())
		{
			InventoryManager.Reward(base.InventoryItems);
		}
		FieldSystem.instance.ShareAllyWindowOff();
		Object.Destroy(base.gameObject);
	}
}
