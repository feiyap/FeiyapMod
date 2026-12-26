using System.Collections;
using System.Collections.Generic;
using Dialogical;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace ChronoArkMod.InUnity.Dialogue;

public class ModDialogueStartEvent : DialogueEvent, ISerializationCallbackReceiver
{
	public Dictionary<DialogueNode, string> FaceImagePairs = new Dictionary<DialogueNode, string>();

	[SerializeField]
	private List<DialogueNode> FaceNodes = new List<DialogueNode>();

	[SerializeField]
	private List<string> FacePaths = new List<string>();

	public Dictionary<DialogueNode, string> StandingImagePairs = new Dictionary<DialogueNode, string>();

	[SerializeField]
	private List<DialogueNode> StandingNodes = new List<DialogueNode>();

	[SerializeField]
	private List<string> StandingPaths = new List<string>();

	public string ModID;

	public string AssetBundlePath;

	public void OnBeforeSerialize()
	{
		StandingNodes.Clear();
		StandingPaths.Clear();
		foreach (KeyValuePair<DialogueNode, string> standingImagePair in StandingImagePairs)
		{
			StandingNodes.Add(standingImagePair.Key);
			StandingPaths.Add(standingImagePair.Value);
		}
		FaceNodes.Clear();
		FacePaths.Clear();
		foreach (KeyValuePair<DialogueNode, string> faceImagePair in FaceImagePairs)
		{
			FaceNodes.Add(faceImagePair.Key);
			FacePaths.Add(faceImagePair.Value);
		}
	}

	public void OnAfterDeserialize()
	{
		StandingImagePairs.Clear();
		for (int i = 0; i < StandingNodes.Count; i++)
		{
			StandingImagePairs.Add(StandingNodes[i], StandingPaths[i]);
		}
		FaceImagePairs.Clear();
		for (int j = 0; j < FaceNodes.Count; j++)
		{
			FaceImagePairs.Add(FaceNodes[j], FacePaths[j]);
		}
	}

	public override IEnumerator EventOn()
	{
		for (int i = 0; i < StandingNodes.Count; i++)
		{
			if (!string.IsNullOrEmpty(StandingPaths[i]))
			{
				StandingNodes[i].Standing_Path = ModManager.getModInfo(ModID).assetInfo.ImageFromAsset(AssetBundlePath, StandingPaths[i]);
			}
		}
		for (int j = 0; j < FaceNodes.Count; j++)
		{
			if (!string.IsNullOrEmpty(FacePaths[j]))
			{
				AsyncOperationHandle<Sprite> asyncOperationHandle = Addressables.LoadAssetAsync<Sprite>(FacePaths[j]);
				ChronoArkAssetLoader.AllHandle.Add(asyncOperationHandle);
				FaceNodes[j].FaceChip = asyncOperationHandle.WaitForCompletion();
			}
		}
		yield break;
	}
}
