using System.Collections.Generic;
using GameDataEditor;

namespace ChronoArkMod.ModData.Settings;

public class InputFieldSetting : SettingEntry
{
	public string Value { get; set; }

	public InputFieldSetting(string key, string displayName, string description, string initialValue, string id)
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
		if (settings.ContainsKey(Key) && settings.TryGetString(Key, out var value))
		{
			Value = value;
		}
	}
}
