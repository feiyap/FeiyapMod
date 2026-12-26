using GameDataEditor;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class ItemItem_Misc : ItemSubPanel
{
	public TMP_InputField MaxStackInputfield;

	public TMP_InputField PriceInputfield;

	public TMP_Dropdown ItemclassDropDown;

	public Toggle outinventoryToggle;

	public override void UpdateItemInfo()
	{
		ItemclassDropDown.ClearOptions();
		ItemclassDropDown.AddOptions(ModEditorInfo.GetGameKey(GDESchemaKeys.ItemClass));
		int valueWithoutNotify = ItemclassDropDown.options.FindIndex((TMP_Dropdown.OptionData o) => o.text == (base.SchemaPanel.Get("Itemclass", includeGame: true) as JValue)?.Value<string>());
		ItemclassDropDown.SetValueWithoutNotify(valueWithoutNotify);
		string text = ItemclassDropDown.options[ItemclassDropDown.value].text;
		base.SchemaPanel.ChangeField("Itemclass", text);
		int num = (base.SchemaPanel.Get("MaxStack", includeGame: true) as JValue)?.Value<int>() ?? 0;
		MaxStackInputfield.text = num.ToString();
		int num2 = (base.SchemaPanel.Get("Price", includeGame: true) as JValue)?.Value<int>() ?? 0;
		PriceInputfield.text = num2.ToString();
		outinventoryToggle.SetNoCallback((base.SchemaPanel.Get("outinventory", includeGame: true) as JValue)?.Value<bool>() ?? false);
	}

	public void MaxStackChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			base.SchemaPanel.ChangeField("MaxStack", result);
		}
	}

	public void MaxStackDelete()
	{
		base.SchemaPanel.DeleteField("MaxStack");
	}

	public void PriceChange(string New)
	{
		if (int.TryParse(New, out var result))
		{
			base.SchemaPanel.ChangeField("Price", result);
		}
	}

	public void PriceDelete()
	{
		base.SchemaPanel.DeleteField("Price");
	}

	public void ItemclassChange(int index)
	{
		string text = ItemclassDropDown.options[index].text;
		base.SchemaPanel.ChangeField("Itemclass", text);
	}

	public void ItemclassDelete()
	{
		base.SchemaPanel.DeleteField("Itemclass");
	}

	public void outinventoryChange(bool Newoutinventory)
	{
		base.SchemaPanel.ChangeField("outinventory", Newoutinventory);
	}

	public void outinventoryDelete()
	{
		base.SchemaPanel.DeleteField("outinventory");
	}
}
