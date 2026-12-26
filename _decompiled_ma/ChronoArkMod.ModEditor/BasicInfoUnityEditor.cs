using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class BasicInfoUnityEditor : ModEditorSubPanel
{
	public TMP_InputField DefaultAssetBundle;

	public override string SubPanelTitle => "Unity Editor";

	public override bool interactable => base.info != null;

	public override void UpdateInfo()
	{
		if (interactable)
		{
			DefaultAssetBundle.text = (base.info.BasicInfoDict["DefaultAssetBundlePath"] as JValue)?.Value<string>();
		}
	}

	public void DefaultAssetBundleChange(string DefaultAssetBundle)
	{
		base.info.BasicInfoDict["DefaultAssetBundlePath"] = DefaultAssetBundle;
		UpdateInfo();
	}

	public void ShowPackage()
	{
		Application.OpenURL("file:///" + Application.streamingAssetsPath);
	}
}
