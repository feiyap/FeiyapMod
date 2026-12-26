using System.Collections.Generic;
using System.Linq;
using Dialogical;
using GameDataEditor;
using Spine.Unity;
using UnityEngine;

public class SkinSpineChange : MonoBehaviour
{
	public ArkCode MainArk;

	[SerializeField]
	private SkeletonAnimation MySpine;

	public string CharKey = "";

	[SerializeField]
	private List<string> SpineSkinKeys = new List<string>();

	public bool IsGlassesChar;

	public Dialogue MyDialogue;

	public List<KeyValuePair> DLCDialoguePathPair;

	private Dictionary<string, string> _dlcDialoguePathDic;

	private DialogueTree OriginDialogueTree;

	private string nowSkinKey = "";

	public void Init()
	{
		if (CharKey.IsEmpty())
		{
			return;
		}
		if (MyDialogue == null && GetComponentInParent<Dialogue>() != null)
		{
			MyDialogue = GetComponentInParent<Dialogue>();
		}
		if (MyDialogue != null)
		{
			OriginDialogueTree = MyDialogue.tree;
		}
		if (MySpine == null)
		{
			MySpine = GetComponent<SkeletonAnimation>();
		}
		_dlcDialoguePathDic = new Dictionary<string, string>();
		foreach (KeyValuePair item in DLCDialoguePathPair)
		{
			_dlcDialoguePathDic.Add(item.Key, item.Value);
		}
		if (!CharacterSkinData.SteamDLCCheck(2780000u) && !CharacterSkinData.SteamDLCCheck(3193720u))
		{
			ChangeSkin("Normal");
		}
		else if (CharacterSkinData.SkinCheck(CharKey, checkOriginSkin: true))
		{
			if (CharacterSkinData.GetSkinData(CharKey).SkinType.Key == GDEItemKeys.Character_SkinType_Swim)
			{
				ChangeSkin("Swim_Skin");
			}
			else if (CharacterSkinData.GetSkinData(CharKey).SkinType.Key == GDEItemKeys.Character_SkinType_Casino)
			{
				ChangeSkin("casino_skin");
			}
		}
	}

	public void ChangeSkin(string skinKey)
	{
		if (CharKey == "Azar" && SaveManager.NowData.storydata.MainStoryProgress < 9)
		{
			return;
		}
		if (!SpineSkinKeys.Contains(skinKey))
		{
			MySpine.initialSkinName = "Normal";
			MySpine.Initialize(overwrite: true);
			return;
		}
		if (skinKey == "Normal" && IsGlassesChar && SaveManager.NowData.GameOptions.DeleteGlasses)
		{
			skinKey = "glass";
		}
		string text = SpineSkinKeys.FirstOrDefault((string v) => v == skinKey);
		if (nowSkinKey != text)
		{
			nowSkinKey = text;
			MySpine.initialSkinName = nowSkinKey;
			MySpine.Initialize(overwrite: true);
		}
		if (skinKey == "Normal" || skinKey == "glass")
		{
			if (OriginDialogueTree != null)
			{
				MyDialogue.tree = OriginDialogueTree;
			}
		}
		else if (MyDialogue != null)
		{
			MyDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(_dlcDialoguePathDic[skinKey], AddressableLoadManager.ManageType.EachStage);
		}
		if (CharKey != "TW_Red" && CharKey != "TW_Blue")
		{
			return;
		}
		bool flag = false;
		SkinSpineChange skinSpineChange = null;
		if (skinKey != "Normal")
		{
			flag = true;
		}
		else if (CharKey == "TW_Red" && skinKey == "Normal")
		{
			skinSpineChange = MainArk.SkinSpineList.FirstOrDefault((SkinSpineChange v) => v.CharKey == "TW_Blue");
			if (skinSpineChange != null && skinSpineChange.nowSkinKey != "Normal")
			{
				flag = true;
			}
		}
		if (!flag)
		{
			return;
		}
		skinSpineChange = MainArk.SkinSpineList.FirstOrDefault((SkinSpineChange v) => v.CharKey == "TW_Red");
		if (!(skinSpineChange != null))
		{
			return;
		}
		if (skinKey == "Normal")
		{
			if (OriginDialogueTree != null)
			{
				skinSpineChange.MyDialogue.tree = skinSpineChange.OriginDialogueTree;
			}
		}
		else
		{
			skinSpineChange.MyDialogue.tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(_dlcDialoguePathDic[skinKey], AddressableLoadManager.ManageType.EachStage);
		}
	}
}
