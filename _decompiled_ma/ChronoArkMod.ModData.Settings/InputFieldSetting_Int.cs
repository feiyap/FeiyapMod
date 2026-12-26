using System.Collections.Generic;
using GameDataEditor;

namespace ChronoArkMod.ModData.Settings;

public class InputFieldSetting_Int : SettingEntry
{
	public int Value { get; set; }

	public InputFieldSetting_Int(string key, string displayName, string description, int initialValue, string id)
		: base(key, displayName, description, id)
	{
		Value = initialValue;
	}

	public override void SaveToModSettings(Dictionary<string, object> settings)
	{
		settings.TryAddOrUpdateValue(Key, Value);
	}

	public override void RestoreFromModSettings(Dictionary<string, object> settings)
	{
		if (settings.ContainsKey(Key) && settings.TryGetInt(Key, out var value))
		{
			Value = value;
		}
	}
}
