using System;

namespace ChronoArkMod.Plugin;

public abstract class ChronoArkPlugin
{
	public string PluginName;

	public string CreatorId;

	public string PluginVersion;

	public string TimeString;

	public string ModId { get; internal set; }

	public abstract void Initialize();

	public abstract void Dispose();

	public virtual void OnModSettingUpdate()
	{
	}

	public virtual void OnModLoaded()
	{
	}

	public ChronoArkPlugin()
	{
		Type type = GetType();
		Type typeFromHandle = typeof(PluginConfig);
		object[] customAttributes = type.GetCustomAttributes(typeFromHandle, inherit: false);
		if (customAttributes.Length != 1)
		{
			PluginVersion = "1.0.0";
			PluginName = GetType().FullName;
			CreatorId = "";
		}
		else
		{
			PluginConfig pluginConfig = (PluginConfig)customAttributes[0];
			PluginName = pluginConfig.Name;
			CreatorId = pluginConfig.CreatorId;
			PluginVersion = pluginConfig.Version;
			TimeString = DateTime.Now.ToString();
		}
	}

	public string GetGuid()
	{
		return "ChronoArkMod.Plugin." + CreatorId + "." + PluginName + ":" + TimeString;
	}
}
