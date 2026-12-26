using System.Collections.Generic;

namespace ChronoArkMod.ModData.Settings;

public abstract class SettingEntry
{
	public string Key;

	private string _DisplayName = "";

	private string _Description = "";

	public string modid;

	public string DisplayName => ModManager.getModInfo(modid).localizationInfo.SyetemLocalizationUpdate(_DisplayName);

	public string Description => ModManager.getModInfo(modid).localizationInfo.SyetemLocalizationUpdate(_Description);

	public SettingEntry(string key, string displayName, string description, string id)
	{
		Key = key;
		_DisplayName = displayName;
		_Description = description;
		modid = id;
	}

	public abstract void SaveToModSettings(Dictionary<string, object> settings);

	public abstract void RestoreFromModSettings(Dictionary<string, object> settings);
}
