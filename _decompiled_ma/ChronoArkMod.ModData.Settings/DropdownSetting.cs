using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

namespace ChronoArkMod.ModData.Settings;

public class DropdownSetting : SettingEntry
{
	public List<string> Options;

	private int _value;

	public int Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = Mathf.Clamp(value, 0, Options.Count - 1);
		}
	}

	public DropdownSetting(string key, string displayName, string description, int initialValue, string id, params string[] options)
		: base(key, displayName, description, id)
	{
		Options = new List<string>(options);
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
