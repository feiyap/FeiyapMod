using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class FactoryImageWiki : ModEditorSubPanel
{
	public static HashSet<string> images = new HashSet<string>();

	public static PathTree imagepathtree = new PathTree();

	public List<TMP_Dropdown> DropDowns = new List<TMP_Dropdown>();

	public bool Inited;

	public TMP_InputField PathInputField;

	public Image Show;

	public override string SubPanelTitle => "Image Wiki";

	public string CatalogPath => Path.Combine(Application.streamingAssetsPath, "aa\\catalog.bundle");

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		Initialize();
	}

	public void UpdateDropDown(int index)
	{
		PathTree pathTree = imagepathtree;
		foreach (TMP_Dropdown dropDown in DropDowns)
		{
			dropDown.options.Clear();
			List<string> list = pathTree.child.Keys.ToList();
			dropDown.AddOptions(list);
			if (list.Count == 0)
			{
				dropDown.gameObject.SetActive(value: false);
			}
			else
			{
				dropDown.gameObject.SetActive(value: true);
				if (dropDown.value >= list.Count)
				{
					dropDown.SetValueWithoutNotify(0);
				}
				pathTree = pathTree.child[list[dropDown.value]];
			}
			dropDown.onValueChanged.RemoveAllListeners();
			dropDown.onValueChanged.AddListener(UpdateDropDown);
		}
		PathInputField.text = pathTree.ToString();
	}

	public void Initialize()
	{
		if (Inited)
		{
			return;
		}
		images.Clear();
		imagepathtree = new PathTree();
		if (!File.Exists(CatalogPath))
		{
			return;
		}
		AssetBundle assetBundle = AssetBundle.LoadFromFile(CatalogPath);
		foreach (IList<IResourceLocation> value in JsonUtility.FromJson<ContentCatalogData>(((TextAsset)assetBundle.LoadAllAssets()[0]).text).CreateLocator().Locations.Values)
		{
			foreach (IResourceLocation item in value)
			{
				if (item.ResourceType == typeof(Sprite))
				{
					images.Add(item.PrimaryKey);
				}
			}
		}
		foreach (string image in images)
		{
			List<string> list = image.Split('/').ToList();
			if (list.Count > 0 && (list[0] == "Assets" || list[0] == "Image"))
			{
				imagepathtree.Add(list);
			}
		}
		assetBundle.Unload(unloadAllLoadedObjects: true);
		Inited = true;
		UpdateDropDown(0);
	}

	public void Load()
	{
		Sprite sprite = Addressables.LoadAssetAsync<Sprite>(PathInputField.text).WaitForCompletion();
		Show.sprite = sprite;
		Show.SetNativeSize();
		Show.useSpriteMesh = true;
	}
}
