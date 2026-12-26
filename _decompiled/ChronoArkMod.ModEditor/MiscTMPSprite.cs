using System.IO;
using ChronoArkMod.ModData;
using DarkTonic.MasterAudio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class MiscTMPSprite : ModEditorSubPanel
{
	public Transform Align;

	public GameObject Prefab;

	public override bool interactable => base.info != null;

	public override string SubPanelTitle => "TextMeshPro Sprite";

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		if (base.info == null)
		{
			return;
		}
		ModAssetInfo assetInfo = ModManager.getModInfo(base.info.ModID).assetInfo;
		Align.DestroyAllChildren();
		foreach (TMP_SpriteAsset tMPSpriteAsset in assetInfo.TMPSpriteAssets)
		{
			GameObject obj = Object.Instantiate(Prefab, Align);
			obj.GetComponentInChildren<TextMeshProUGUI>().text = "Your TMP Sprite Asset(<sprite name=\"" + tMPSpriteAsset.name + "\">) can be used by typing ";
			obj.GetComponentInChildren<InputField>().text = "<sprite name=\"" + tMPSpriteAsset.name + "\">";
		}
	}

	public void OpenTMPFolder()
	{
		string text = Path.Combine(base.info.DirectoryPath, "TMP_SpriteAssets");
		Application.OpenURL("file:///" + text);
	}

	public void OnUpdateBtnClicked()
	{
		ModAssetInfo assetInfo = ModManager.getModInfo(base.info.ModID).assetInfo;
		assetInfo.UnLoad_TMPSpriteAssets();
		assetInfo.Load_TMPSpriteAssets();
		UpdateInfo();
	}
}
