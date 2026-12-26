using System.Collections.Generic;
using ChronoArkMod.ModData;
using GameDataEditor;
using UnityEngine;

namespace ChronoArkMod;

public abstract class CustomGDE
{
	internal Dictionary<string, object> gdata = new Dictionary<string, object>();

	internal bool ReadFromJson;

	public abstract ModDefinition myMod { get; }

	internal string Schema => GetSchema();

	public ModInfo modInfo => ModManager.getModInfo(myMod.ModId);

	public ModAssetInfo assetInfo => modInfo.assetInfo;

	public string key => Key();

	internal abstract string GetSchema();

	internal void ReadJson()
	{
		ModGDEInfo gdeinfo = modInfo.gdeinfo;
		if (gdeinfo.gdatas.ContainsKey(key))
		{
			gdata = gdeinfo.gdatas[key] as Dictionary<string, object>;
			ReadFromJson = true;
		}
		gdata.TryAddOrUpdateValue("_gdeSchema", Schema);
	}

	internal void SetAndLoad()
	{
		SetValue();
		myMod.AfterCustomGDESetValue(this);
		ModGDEInfo gdeinfo = modInfo.gdeinfo;
		gdeinfo.gdatas[key] = gdata;
		ModGDEInfo.LoadingType loadingType = GetLoadingType();
		if (!ReadFromJson)
		{
			switch (loadingType)
			{
			case ModGDEInfo.LoadingType.Add:
				gdeinfo.Add.Add(key);
				break;
			case ModGDEInfo.LoadingType.Replace:
				gdeinfo.Replace.Add(key);
				break;
			case ModGDEInfo.LoadingType.AddItemToList:
				gdeinfo.AddItemToList.Add(key);
				break;
			case ModGDEInfo.LoadingType.RemoveItemFromList:
				gdeinfo.AddItemToList.Add(key);
				break;
			}
			gdeinfo.key_schema[key] = Schema;
		}
	}

	public virtual string Key()
	{
		return myMod.ModKey(GetType());
	}

	public static string TypeName<T>() where T : Passive_Char
	{
		return typeof(T).AssemblyQualifiedName;
	}

	internal void Destroy()
	{
		gdata.Clear();
		GetType().DestorySingleton();
	}

	public abstract void SetValue();

	public abstract ModGDEInfo.LoadingType GetLoadingType();

	public CustomGDE()
	{
	}
}
public abstract class CustomGDE<Mod> : CustomGDE where Mod : ModDefinition
{
	public override ModDefinition myMod => Singleton<Mod>.Instance;

	public string RegisterSpriteFromImageFile(string FilePath)
	{
		return base.assetInfo.ImageFromFile(FilePath);
	}

	public string RegisterSpriteFromAssetBundle(string AssetBundlePath, string FilePath)
	{
		return base.assetInfo.ImageFromAsset(AssetBundlePath, FilePath);
	}

	public string RegisterObjectFromAssetBundle<T>(string AssetBundlePath, string FilePath) where T : Object
	{
		return base.assetInfo.ObjectFromAsset<T>(AssetBundlePath, FilePath);
	}

	public static string ModKey<T>() where T : CustomGDE<Mod>
	{
		return ModByCodes.ModKey<T>();
	}
}
