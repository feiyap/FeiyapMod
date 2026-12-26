using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using DarkTonic.MasterAudio;
using GameDataEditor;

[Serializable]
public class RandomEventBaseScript
{
	[XmlIgnore]
	public InventoryManager MyInven;

	[XmlIgnore]
	public RandomEventUI MyUI;

	[XmlIgnore]
	public GDERandomEventData MainData;

	public bool Inited;

	[XmlIgnore]
	public EventObject MyEventObejct;

	public List<SaveButtonState> SaveButton;

	public string MainDesc;

	[XmlIgnore]
	public List<string> Orderstrings => MainData.OrderStrings;

	public void EventDisable()
	{
		MyUI.MainEventObject.Useless();
	}

	public void EventDisable(string Text)
	{
		MyUI.MainEventObject.Useless();
		ChangeDesc(Text, buttonoff: true);
	}

	public virtual void UseButton1()
	{
	}

	public virtual void UseButton2()
	{
	}

	public virtual void UseButton3()
	{
	}

	public virtual void UseButton4()
	{
	}

	public virtual bool SpacialApp()
	{
		return false;
	}

	public virtual void EventInit()
	{
	}

	public void EventInit_Base()
	{
		SaveButton = new List<SaveButtonState>();
		for (int i = 0; i < 4; i++)
		{
			SaveButton.Add(default(SaveButtonState));
		}
		MainDesc = "";
		if (StageSystem.instance != null && StageSystem.instance.Map != null)
		{
			StageSystem.instance.SightView(StageSystem.instance.PlayerPos);
			FieldSystem.instance.MiniMap.MapImages[(int)StageSystem.instance.PlayerPos.x, (int)StageSystem.instance.PlayerPos.y].SightUpdate(Way: false);
		}
	}

	public void EventOpen_Base()
	{
		MyUI.transform.SetParent(FieldSystem.instance.RandomEventUITrans);
		if (MainDesc != "" && MainDesc != null)
		{
			LoadTexts();
			return;
		}
		MainDesc = MyUI.NowMainString;
		for (int i = 0; i < 4; i++)
		{
			SaveButtonState value = new SaveButtonState
			{
				Desc = MyUI.ButtonTexts[i].text,
				Tooltip = MyUI.ButtonTooltips[i].TooltipString,
				Enable = MyUI.ButtonList[i].gameObject.activeSelf
			};
			SaveButton[i] = value;
		}
	}

	public virtual void EventOpen()
	{
	}

	public virtual string DescExtended(string OriginalDesc)
	{
		return OriginalDesc;
	}

	public void ChangeDesc(string Desc, bool buttonoff)
	{
		MyUI.NowMainString = Desc;
		MainDesc = Desc;
		if (buttonoff)
		{
			for (int i = 0; i < MyUI.ButtonList.Count; i++)
			{
				MyUI.ButtonList[i].gameObject.SetActive(value: false);
				SaveButtonState(i);
			}
			if (MyInven.InventoryItems != null && MyInven.InventoryItems.Count > 0 && !MyInven.ItemView)
			{
				foreach (ItemBase inventoryItem in MyInven.InventoryItems)
				{
					if (inventoryItem != null && PartyInventory.InvenM.AddNewItem(inventoryItem))
					{
						MasterAudio.PlaySound("SE_ItemAllGet");
						MyInven.DelItem(inventoryItem);
						break;
					}
				}
				for (int j = 0; j < MyInven.Align.transform.childCount; j++)
				{
					MyInven.Align.transform.GetChild(j).gameObject.SetActive(value: false);
				}
			}
			MyUI.BackButton.SetActive(value: true);
		}
		MyUI.LayoutUpdate();
	}

	public virtual void ButtonTextChange(int ButtonNum, string ButtonText, string ButtonTooltip = "")
	{
		MyUI.ButtonList[ButtonNum].gameObject.SetActive(value: true);
		MyUI.ButtonTexts[ButtonNum].text = ButtonText;
		if (ButtonTooltip != "")
		{
			MyUI.ButtonTooltips[ButtonNum].enabled = true;
			MyUI.ButtonTooltips[ButtonNum].TooltipString = ButtonTooltip;
		}
		else
		{
			MyUI.ButtonTooltips[ButtonNum].enabled = false;
		}
		SaveButtonState(ButtonNum, ButtonText, ButtonTooltip, enabled: true);
		MyUI.LayoutUpdate();
	}

	public void ButtonOff(int Num)
	{
		MyUI.ButtonList[Num].gameObject.SetActive(value: false);
		SaveButtonState(Num, "", "");
		MyUI.LayoutUpdate();
	}

	public void FieldAllyTargetOn(FieldSystem.FieldTargetClickDel ClickDel)
	{
		FieldSystem.instance.TargetSelecting = true;
		FieldSystem.instance.ClickDelegate = ClickDel;
		FieldSystem.instance.TopWindow.SetActive(value: true);
		foreach (AllyWindow item in FieldSystem.instance.PartyWindow)
		{
			if (!item.Info.Incapacitated)
			{
				TargetSelects.FieldTarget(item);
				break;
			}
		}
	}

	private void SaveButtonState(int index, string desc = null, string tooltip = null, bool enabled = false)
	{
		SaveButtonState value = default(SaveButtonState);
		if (desc == null)
		{
			value.Desc = SaveButton[index].Desc;
		}
		else
		{
			value.Desc = desc;
		}
		if (tooltip == null)
		{
			value.Tooltip = SaveButton[index].Tooltip;
		}
		else
		{
			value.Tooltip = tooltip;
		}
		value.Enable = enabled;
		SaveButton[index] = value;
	}

	private void LoadTexts()
	{
		MyUI.NowMainString = MainDesc;
		for (int i = 0; i < 4; i++)
		{
			MyUI.ButtonTexts[i].text = SaveButton[i].Desc;
			MyUI.ButtonTooltips[i].TooltipString = SaveButton[i].Tooltip;
			MyUI.ButtonList[i].gameObject.SetActive(SaveButton[i].Enable);
			MyUI.ButtonTooltips[i].enabled = SaveButton[i].Enable;
		}
	}
}
