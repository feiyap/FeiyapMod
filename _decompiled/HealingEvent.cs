using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealingEvent : MonoBehaviour
{
	public SelectButtons ButtonsUI;

	public EventObject Eventobj;

	private Healing Main;

	public TextMeshProUGUI ButtonText;

	public Button Healbutton;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Init(EventObject Evo, Healing MainEn)
	{
		Main = MainEn;
		Eventobj = Evo;
		List<ButtonData> list = new List<ButtonData>();
		ButtonData buttonData = new ButtonData();
		buttonData.Text = ScriptLocalization.UI_Field_Object_Healing.Use;
		buttonData.NoDelete = true;
		buttonData.call = delegate
		{
			Healing();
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
		FieldSystem.instance.ShareAllyWindowEquipOn();
	}

	public void FixedUpdate()
	{
		if (Main.First)
		{
			ButtonText.text = ScriptLocalization.UI_Field_Object_Healing.Use + " (800 " + ScriptLocalization.System.Gold + ")";
		}
		else
		{
			ButtonText.text = ScriptLocalization.UI_Field_Object_Healing.Use + " (" + ScriptLocalization.UI_Field_Object_Enchant.Sale + ")";
		}
		if (Main.First && PlayData.Gold < 800)
		{
			Healbutton.interactable = false;
		}
		else
		{
			Healbutton.interactable = true;
		}
	}

	public void Healing()
	{
		Eventobj.ChainUse();
		if (Main.First)
		{
			PlayData.Gold -= 800;
		}
		else
		{
			Main.First = true;
		}
		foreach (Character item in PlayData.TSavedata.Party)
		{
			if (item.Incapacitated)
			{
				item.Incapacitated = false;
				item.Hp = 1;
				item.HealHP((int)Misc.PerToNum(item.get_stat.maxhp, 25f), view: true);
			}
			else
			{
				item.HealHP((int)Misc.PerToNum(item.get_stat.maxhp, 40f), view: true);
			}
		}
	}

	public void ESC()
	{
		FieldSystem.instance.ShareAllyWindowOff();
		Eventobj.ReturnMap();
		Object.Destroy(base.gameObject);
	}
}
