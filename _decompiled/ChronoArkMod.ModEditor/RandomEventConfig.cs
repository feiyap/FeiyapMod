using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class RandomEventConfig : ModEditorSubPanel_Schema
{
	public Toggle RareEventToggle;

	public Toggle SpecialAppearanceToggle;

	public Toggle ItemSlotViewToggle;

	public TMP_InputField UseItemSlotInputfield;

	public override string SubPanelTitle => "Config";

	public override bool interactable
	{
		get
		{
			if (!base.NowKeyID.IsNullOrEmpty())
			{
				return base.info != null;
			}
			return false;
		}
	}

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		if (interactable)
		{
			RareEventToggle.isOn = (base.Main_Schema.Get("RareEvent", includeGame: true) as JValue)?.Value<bool>() ?? false;
			SpecialAppearanceToggle.isOn = (base.Main_Schema.Get("SpecialAppearance", includeGame: true) as JValue)?.Value<bool>() ?? false;
			ItemSlotViewToggle.isOn = (base.Main_Schema.Get("ItemSlotView", includeGame: true) as JValue)?.Value<bool>() ?? false;
			int num = (base.Main_Schema.Get("UseItemSlot", includeGame: true) as JValue)?.Value<int>() ?? 0;
			UseItemSlotInputfield.text = num.ToString();
		}
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
	}

	public void RareEventChange(bool NewRareEvent)
	{
		ChangeField("RareEvent", NewRareEvent);
	}

	public void RareEventDelete()
	{
		DeleteField("RareEvent");
	}

	public void SpecialAppearanceChange(bool NewSpecialAppearance)
	{
		ChangeField("SpecialAppearance", NewSpecialAppearance);
	}

	public void SpecialAppearanceDelete()
	{
		DeleteField("SpecialAppearance");
	}

	public void ItemSlotViewChange(bool NewItemSlotView)
	{
		ChangeField("ItemSlotView", NewItemSlotView);
	}

	public void ItemSlotViewDelete()
	{
		DeleteField("ItemSlotView");
	}

	public void UseItemSlotChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			ChangeField("UseItemSlot", result);
		}
	}

	public void UseItemSlotDelete()
	{
		DeleteField("UseItemSlot");
	}
}
