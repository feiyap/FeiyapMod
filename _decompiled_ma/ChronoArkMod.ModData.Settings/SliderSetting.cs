using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

namespace ChronoArkMod.ModData.Settings;

public class SliderSetting : SettingEntry
{
	public readonly float MinValue;

	public readonly float MaxValue;

	public readonly float StepSize;

	private float _value;

	public float Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = Mathf.Clamp(value, MinValue, MaxValue);
		}
	}

	public SliderSetting(string key, string displayName, string description, float initValue, float minValue, float maxValue, float stepSize, string id)
		: base(key, displayName, description, id)
	{
		MinValue = minValue;
		MaxValue = maxValue;
		StepSize = stepSize;
		Value = initValue;
	}

	public override void SaveToModSettings(Dictionary<string, object> settings)
	{
		settings.TryAddOrUpdateValue(Key, Value);
	}

	public override void RestoreFromModSettings(Dictionary<string, object> settings)
	{
		if (settings.ContainsKey(Key) && settings.TryGetFloat(Key, out var value))
		{
			Value = value;
		}
	}
}
