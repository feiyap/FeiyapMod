using System.Collections.Generic;
using DarkTonic.MasterAudio;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RelicChestEvent : InventoryManager
{
	public SelectButtons ButtonsUI;

	public EventObject Eventobj;

	private RelicChset Main;

	public Button ChoiceButton;

	public TextMeshProUGUI ChoiceText;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Init(EventObject Evo, RelicChset MainEn)
	{
		Main = MainEn;
		CreateInven(Main.Relics);
		Eventobj = Evo;
		List<ButtonData> list = new List<ButtonData>();
		ButtonData buttonData = new ButtonData();
		buttonData.Text = ScriptLocalization.UI_Field_Object_RelicChest.Use;
		buttonData.NoDelete = true;
		buttonData.call = delegate
		{
			OpenRelicInven();
		};
		ButtonData buttonData2 = new ButtonData();
		buttonData2.Text = ScriptLocalization.UI_Field_Object.Leave;
		buttonData2.call = delegate
		{
			ESC();
		};
		list.Add(buttonData);
		list.Add(buttonData2);
		ButtonsUI.Init(list);
	}

	public void FixedUpdate()
	{
		if (Main.Opend && !Main.Used)
		{
			Align.SetActive(value: true);
		}
		if (Main.Used)
		{
			Align.SetActive(value: false);
			ButtonsUI.Buttons[0].Text.text = ScriptLocalization.UI_Field_Object_RelicChest.RelicCase;
			ChoiceText.text = ScriptLocalization.UI_Field_Object_RelicChest.RelicCase;
		}
	}

	public void OpenRelicInven()
	{
		MasterAudio.PlaySound("Open_Skulls");
		if (!Main.Opend)
		{
			Eventobj.ChainUse();
			Main.Opend = true;
		}
		else
		{
			UIManager.InstantiateActive(UIManager.inst.ArkPartUI);
		}
	}

	public void ESC()
	{
		Eventobj.ReturnMap();
		Object.Destroy(base.gameObject);
	}

	public override void UseScriptFunc(ItemObject itemob)
	{
		InventoryManager.Reward(itemob.Item);
		Main.Used = true;
	}
}
