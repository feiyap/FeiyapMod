using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class ModSettingEntryListEditorElement : ListEditorElement<ModSettingEntryInfo>
{
	public TMP_Dropdown SettingTypeDropdown;

	public List<GameObject> ToggleSettings;

	public List<GameObject> SliderSettings;

	public List<GameObject> DropdownSettings;

	public List<GameObject> InputFieldSettings;

	public List<GameObject> InputFieldSetting_Ints;

	public TMP_InputField SettingKeyInputfield;

	public TMP_InputField DisplayNameInputfield;

	public TMP_InputField DescriptionInputfield;

	public Toggle InitValue_Toggle_Toggle;

	public TMP_InputField InitValue_Slider_Inputfield;

	public TMP_InputField Max_Slider_Inputfield;

	public TMP_InputField Min_Slider_Inputfield;

	public TMP_InputField StepSize_Slider_Inputfield;

	public TMP_InputField InitValue_Dropdown_Inputfield;

	public ListEditorV2 ListEditor_Options_Dropdown;

	public TMP_InputField InputField_Options_Dropdown;

	public TMP_InputField InitValue_InputFieldInputfield;

	public TMP_InputField InitValue_InputFieldInt_Inputfield;

	public void SetActive(List<GameObject> list, bool active)
	{
		list?.ForEach(delegate(GameObject e)
		{
			e.SetActive(active);
		});
	}

	public override void RefreshUI()
	{
		SettingTypeDropdown.ClearOptions();
		SettingTypeDropdown.AddOptions(new List<string> { "ToggleSetting", "SliderSetting", "DropdownSetting", "InputFieldSetting", "InputFieldSetting_Int" });
		SetActive(ToggleSettings, active: false);
		SetActive(SliderSettings, active: false);
		SetActive(DropdownSettings, active: false);
		SetActive(InputFieldSettings, active: false);
		SetActive(InputFieldSetting_Ints, active: false);
		SettingKeyInputfield.text = Value.SettingKey;
		DisplayNameInputfield.text = Value.DisplayName;
		DescriptionInputfield.text = Value.Description;
		switch (Value.SettingType)
		{
		case "ToggleSetting":
			SettingTypeDropdown.SetValueWithoutNotify(0);
			SetActive(ToggleSettings, active: true);
			InitValue_Toggle_Toggle.SetNoCallback(Value.InitValue_Toggle);
			break;
		case "SliderSetting":
			SettingTypeDropdown.SetValueWithoutNotify(1);
			SetActive(SliderSettings, active: true);
			InitValue_Slider_Inputfield.text = Value.InitValue_Slider.ToString();
			Max_Slider_Inputfield.text = Value.Max_Slider.ToString();
			Min_Slider_Inputfield.text = Value.Min_Slider.ToString();
			StepSize_Slider_Inputfield.text = Value.StepSize_Slider.ToString();
			break;
		case "DropdownSetting":
			SettingTypeDropdown.SetValueWithoutNotify(2);
			InitValue_Dropdown_Inputfield.text = Value.InitValue_Dropdown.ToString();
			ListEditor_Options_Dropdown.SetDatas(Value.Options_Dropdown);
			SetActive(DropdownSettings, active: true);
			break;
		case "InputFieldSetting":
			SettingTypeDropdown.SetValueWithoutNotify(3);
			InitValue_InputFieldInputfield.text = Value.InitValue_InputField;
			SetActive(InputFieldSettings, active: true);
			break;
		case "InputFieldSetting_Int":
			SettingTypeDropdown.SetValueWithoutNotify(4);
			SetActive(InputFieldSetting_Ints, active: true);
			InitValue_InputFieldInt_Inputfield.text = Value.InitValue_InputFieldInt.ToString();
			break;
		}
	}

	public void ChangeSettingType(int index)
	{
		Value.SettingType = SettingTypeDropdown.options[index].text;
		Set(Value);
	}

	public void ChangeSettingKey(string New)
	{
		Value.SettingKey = New;
		Set(Value);
	}

	public void ChangeDisplayName(string New)
	{
		Value.DisplayName = New;
		Set(Value);
	}

	public void ChangeDescription(string New)
	{
		Value.Description = New;
		Set(Value);
	}

	public void ChangeInitValue_Toggle(bool New)
	{
		Value.InitValue_Toggle = New;
		Set(Value);
	}

	public void ChangeInitValue_Slider(string s)
	{
		if (float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			Value.InitValue_Slider = result;
			Set(Value);
		}
	}

	public void ChangeMax_Slider(string s)
	{
		if (float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			Value.Max_Slider = result;
			Set(Value);
		}
	}

	public void ChangeMin_Slider(string s)
	{
		if (float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			Value.Min_Slider = result;
			Set(Value);
		}
	}

	public void ChangeStepSize_Slider(string s)
	{
		if (float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			Value.StepSize_Slider = result;
			Set(Value);
		}
	}

	public void ChangeInitValue_Dropdown(string s)
	{
		if (int.TryParse(s, out var result))
		{
			Value.InitValue_Dropdown = result;
			Set(Value);
		}
	}

	public void ChangeOptions_Dropdown()
	{
		List<string> options_Dropdown = ListEditor_Options_Dropdown.Get<string>();
		Value.Options_Dropdown = options_Dropdown;
		Set(Value);
	}

	public void AddOption()
	{
		string text = InputField_Options_Dropdown.text;
		if (!text.IsNullOrEmpty())
		{
			ListEditor_Options_Dropdown.AddData(text);
			ChangeOptions_Dropdown();
		}
	}

	public void ChangeInitValue_InputField(string New)
	{
		Value.InitValue_InputField = New;
		Set(Value);
	}

	public void ChangeInitValue_InputFieldInt(string s)
	{
		if (int.TryParse(s, out var result))
		{
			Value.InitValue_InputFieldInt = result;
			Set(Value);
		}
	}
}
