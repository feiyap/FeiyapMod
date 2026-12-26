using System;

namespace ChronoArkMod.Plugin;

public class PluginConfig : Attribute
{
	public string Name;

	public string CreatorId;

	public string Version;

	public PluginConfig(string pluginName, string creatorId, string pluginVersion)
	{
		Name = pluginName;
		CreatorId = creatorId;
		Version = pluginVersion;
	}
}
