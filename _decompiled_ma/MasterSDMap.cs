using System.Collections;
using Dialogical;
using GameDataEditor;
using Spine.Unity;
using UnityEngine;

public class MasterSDMap : MonoBehaviour
{
	public Dialogue MainStory6_1_Dialogue;

	public GameObject PhoenixSD;

	public GameObject PassiveObj;

	private Vector3 pos;

	public GameObject NPCObj;

	public GameObject PhoenixNPCObj;

	public Transform[] PartyMember;

	public SkeletonAnimation[] PartyMember_SK;

	public Dialogue[] PartyMember_Dial;

	public Dialogue[] PartyMember_DialEnd;

	public GameObject[] PartyTalkMark;

	public DialogueTree[] PartyTrees;

	public DialogueTree[] PartyTreesEnd;

	public SkeletonDataAsset[] PartySpines;

	public SpecialStore specialStore;

	private void Start()
	{
		if (!PlayData.TSavedata.IsReplay)
		{
			FieldSystem.instance.RogurLikeGameStart();
		}
		if (PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode || PlayData.TSavedata.IsReplay)
		{
			NPCObj.SetActive(value: false);
			PhoenixNPCObj.SetActive(value: true);
			MainStory6_1_On();
		}
		else
		{
			PhoenixSD.SetActive(value: false);
			StartCoroutine(UIManager.inst.FadeSquare_In());
			NPCObj.SetActive(value: true);
			PhoenixNPCObj.SetActive(value: false);
		}
		pos = PassiveObj.transform.localPosition;
		FieldSystem.instance.Playercontrol.SpeedPer = 100;
		Transform[] partyMember = PartyMember;
		for (int i = 0; i < partyMember.Length; i++)
		{
			partyMember[i].gameObject.SetActive(value: false);
		}
		for (int j = 0; j < PlayData.TSavedata.Party.Count; j++)
		{
			PartySpine(j, PlayData.TSavedata.Party[j].KeyData);
		}
		bool flag = false;
		foreach (Character item in PlayData.TSavedata.Party)
		{
			if (!item.Incapacitated)
			{
				flag = true;
			}
		}
		if (flag)
		{
			return;
		}
		foreach (Character item2 in PlayData.TSavedata.Party)
		{
			if (item2.Incapacitated)
			{
				item2.Incapacitated = false;
			}
			item2.HealHP(99);
		}
	}

	private void Update()
	{
		PassiveObj.transform.localPosition = new Vector3(pos.x, pos.y, -0.4f);
	}

	public void MainStory6_1End()
	{
		StartCoroutine(Co_MainStory6_1End());
	}

	private IEnumerator Co_MainStory6_1End()
	{
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out());
		yield return new WaitForSeconds(0.5f);
		PhoenixSD.SetActive(value: false);
		NPCObj.SetActive(value: true);
		yield return new WaitForSeconds(1f);
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In());
		UIOn();
	}

	private void MainStory6_1_On()
	{
		StartCoroutine(Co_MainStory6_1_On());
	}

	private IEnumerator Co_MainStory6_1_On()
	{
		if (SaveManager.NowData.GameOptions.CasualMode)
		{
			yield return StartCoroutine(UIManager.inst.FadeSquare_In());
		}
		MainStory6_1_Dialogue.gameObject.SetActive(value: true);
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In());
		UIManager.inst.CallSkipNotice(2.5f);
		if (!PlayData.TSavedata.IsReplay)
		{
			MainStory6_1_Dialogue.DialogueEnd.RemoveAllListeners();
			MainStory6_1_Dialogue.DialogueEnd.AddListener(delegate
			{
				PlayData.IsSkip = false;
				MainStory6_1End();
			});
		}
		else
		{
			MainStory6_1_Dialogue.DialogueEnd.RemoveAllListeners();
			MainStory6_1_Dialogue.DialogueEnd.AddListener(delegate
			{
				PlayData.IsSkip = false;
				FieldSystem.instance.ReturnToReplayUI();
			});
		}
		MainStory6_1_Dialogue.Activate();
	}

	public void PlayerLookRight()
	{
		FieldSystem.instance.Playercontrol.Right = true;
	}

	public void GoMasterMap()
	{
		Debug.Log("충돌");
		StartCoroutine(Co_GoMasterMap());
	}

	private IEnumerator Co_GoMasterMap()
	{
		yield return StartCoroutine(UIManager.inst.FadeSquare_Out());
		yield return new WaitForSeconds(1f);
		FieldSystem.instance.GoMaster3DMap(-1);
	}

	public void UIOff()
	{
		UIManager.FieldUIOff();
	}

	public void UIOn()
	{
		UIManager.FieldUIOn();
	}

	public bool CheckCrimsonDialogue(string KeyData)
	{
		Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(KeyData);
		bool result = false;
		if (charData.FriendshipLV < 3)
		{
			result = true;
		}
		if (!charData.IsCrimsonDialogue)
		{
			result = true;
		}
		return result;
	}

	public void PartySpine(int Num, string KeyData)
	{
		int num = -1;
		bool flag = false;
		Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(KeyData);
		if (KeyData == GDEItemKeys.Character_Azar)
		{
			num = -1;
		}
		else if (KeyData == GDEItemKeys.Character_ShadowPriest)
		{
			num = 0;
		}
		else if (KeyData == GDEItemKeys.Character_Hein)
		{
			num = 1;
		}
		else if (KeyData == GDEItemKeys.Character_Queen)
		{
			num = 2;
		}
		else if (KeyData == GDEItemKeys.Character_Prime)
		{
			num = 3;
		}
		else if (KeyData == GDEItemKeys.Character_Joey)
		{
			num = 4;
		}
		else if (KeyData == GDEItemKeys.Character_Mement)
		{
			num = 5;
		}
		else if (KeyData == GDEItemKeys.Character_Lian)
		{
			num = 6;
		}
		else if (KeyData == GDEItemKeys.Character_MissChain)
		{
			num = 7;
		}
		else if (KeyData == GDEItemKeys.Character_Control)
		{
			num = 8;
		}
		else if (!(KeyData == GDEItemKeys.Character_Phoenix))
		{
			if (KeyData == GDEItemKeys.Character_Priest)
			{
				num = 10;
			}
			else if (KeyData == GDEItemKeys.Character_SilverStein)
			{
				num = 11;
			}
			else if (KeyData == GDEItemKeys.Character_Sizz)
			{
				num = 12;
			}
			else if (KeyData == GDEItemKeys.Character_Trisha)
			{
				num = 13;
			}
			else if (KeyData == GDEItemKeys.Character_TW_Red)
			{
				num = 14;
			}
			else if (KeyData == GDEItemKeys.Character_TW_Blue)
			{
				num = 15;
			}
			else if (KeyData == GDEItemKeys.Character_Ilya)
			{
				num = 16;
			}
			else if (KeyData == GDEItemKeys.Character_Leryn)
			{
				num = 17;
				if (charData.FriendshipLV < 3 || !charData.IsCrimsonDialogue)
				{
					flag = true;
				}
			}
			else if (KeyData == GDEItemKeys.Character_Momori)
			{
				num = 18;
			}
		}
		if (num == -1)
		{
			PartyMember[Num].gameObject.SetActive(value: false);
			return;
		}
		PartyMember_SK[Num].skeletonDataAsset = PartySpines[num];
		PartyMember_SK[Num].Initialize(overwrite: true);
		PartyMember_SK[Num].loop = true;
		if (CheckCrimsonDialogue(KeyData))
		{
			PartyMember_Dial[Num].ParameterStr = new GDECharacterData(KeyData).name;
			PartyMember_DialEnd[Num].ParameterStr = new GDECharacterData(KeyData).name;
			string path = "Assets/Dialogical/Dialogues/NeedMoreFriendShip.asset";
			if (flag)
			{
				path = "Assets/Dialogical/Dialogues/FS_NeedMoreFriendShip_Leryn.asset";
			}
			PartyMember_Dial[Num].tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(path, AddressableLoadManager.ManageType.Stage);
			PartyMember_DialEnd[Num].tree = AddressableLoadManager.LoadAsyncCompletion<DialogueTree>(path, AddressableLoadManager.ManageType.Stage);
			PartyTalkMark[Num].SetActive(value: false);
		}
		else
		{
			PartyMember_Dial[Num].tree = PartyTrees[num];
			PartyMember_Dial[Num].IsSkip = true;
			PartyMember_Dial[Num].DialogueEnd.AddListener(delegate
			{
				PartyTalkMark[Num].SetActive(value: false);
				LevelCheck_FriendShip(KeyData);
				if (KeyData == GDEItemKeys.Character_TW_Red || KeyData == GDEItemKeys.Character_TW_Blue)
				{
					PartyMember[0].GetComponent<DialogueAgain>().FlagOn();
					PartyMember[1].GetComponent<DialogueAgain>().FlagOn();
					PartyTalkMark[0].SetActive(value: false);
					PartyTalkMark[1].SetActive(value: false);
				}
				PlayData.IsSkip = false;
			});
			PartyMember_DialEnd[Num].tree = PartyTreesEnd[num];
			PartyTalkMark[Num].SetActive(charData.FriendshipLV != 4);
		}
		PartyMember[Num].gameObject.SetActive(value: true);
	}

	private void LevelCheck_FriendShip(string KeyData)
	{
		if (!(KeyData == GDEItemKeys.Character_TW_Red) && !(KeyData == GDEItemKeys.Character_TW_Blue))
		{
			Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(KeyData);
			if (charData.IsCrimsonDialogue && charData.FriendshipLV == 3)
			{
				UIManager.InstantiateActiveAddressable(UIManager.inst.CompleteUI, AddressableLoadManager.ManageType.EachStage).GetComponent<FriendShipCompleteUI>().MaxLevel(KeyData);
			}
		}
	}
}
