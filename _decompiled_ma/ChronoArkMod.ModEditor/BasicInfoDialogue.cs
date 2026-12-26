using System;
using System.Collections.Generic;
using System.Linq;
using ChronoArkMod.DialogueCreate;
using Dialogical;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class BasicInfoDialogue : ModEditorSubPanel
{
	public TMP_InputField AssetBundlePath;

	public TMP_Dropdown Trees;

	public List<DialogueTree> BundleTrees = new List<DialogueTree>();

	public List<object> AllTrees = new List<object>();

	public override bool interactable => base.info != null;

	public override string SubPanelTitle => "Dialogue";

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		if (!interactable)
		{
			return;
		}
		if (string.IsNullOrEmpty(AssetBundlePath.text) && base.info.BasicInfoDict.TryGetValue("DefaultAssetBundlePath", out JToken value))
		{
			AssetBundlePath.text = value.ToString();
			BundleChange(value.ToString());
		}
		if (BundleTrees.Any((DialogueTree t) => t == null))
		{
			BundleTrees.Clear();
			AssetBundle assetBundle = ModManager.getModInfo(base.info.ModID).assetInfo.GetAssetBundle(AssetBundlePath.text);
			BundleTrees.AddRange(assetBundle.LoadAllAssets<DialogueTree>());
		}
		AllTrees.Clear();
		AllTrees.AddRange(BundleTrees);
		AllTrees.AddRange(base.info.GetScripts<DialogueCreator>());
		Trees.ClearOptions();
		Trees.AddOptions(AllTrees.Select(delegate(object o)
		{
			if (o is DialogueTree dialogueTree)
			{
				return dialogueTree.name;
			}
			return (o is Type type) ? ("[Dialogue Creator]" + type.FullName) : o.ToString();
		}).ToList());
	}

	public void BundleChange(string NEW)
	{
		AssetBundle assetBundle = ModManager.getModInfo(base.info.ModID).assetInfo.GetAssetBundle(AssetBundlePath.text);
		BundleTrees.AddRange(assetBundle.LoadAllAssets<DialogueTree>());
		UpdateInfo();
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
		AssetBundlePath.text = "";
		BundleTrees.Clear();
	}

	public void PlayDialogue()
	{
		object obj = AllTrees[Trees.value];
		if (obj is DialogueTree tree)
		{
			SaveManager.DialoguePlay(tree);
		}
		else if (obj is Type type)
		{
			SaveManager.DialoguePlay(type.GetSingletonAs<DialogueCreator>().CreateDialogueTree());
		}
	}
}
