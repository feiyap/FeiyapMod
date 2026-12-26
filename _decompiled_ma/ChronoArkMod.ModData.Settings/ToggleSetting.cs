using System.Collections.Generic;
using GameDataEditor;

namespace ChronoArkMod.ModData.Settings;

public class ToggleSetting : SettingEntry
{
	public bool Value { get; set; }

	public ToggleSetting(string key, string displayName, string description, bool initValue, string id)
		: base(key, displayName, description, id)
	{
		Value = initValue;
	}

	public override void SaveToModSettings(Dictionary<string, object> settings)
	{
		settings.TryAddOrUpdateValue(Key, Value);
	}

	public override void RestoreFromModSettings(Dictionary<string, object> settings)
	{
		if (settings.ContainsKey(Key) && settings.TryGetBool(Key, out var value))
		{
			Value = value;
		}
	}
}
