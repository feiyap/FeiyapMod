using System.Collections.Generic;

namespace ChronoArkMod.ModEditor;

public class ModSettingEntryInfo
{
	public string SettingType = "";

	public string SettingKey = "";

	public string DisplayName = "";

	public string Description = "";

	public bool InitValue_Toggle;

	public float InitValue_Slider;

	public float Max_Slider;

	public float Min_Slider;

	public float StepSize_Slider;

	public int InitValue_Dropdown;

	public List<string> Options_Dropdown = new List<string>();

	public string InitValue_InputField = "";

	public int InitValue_InputFieldInt;
}
