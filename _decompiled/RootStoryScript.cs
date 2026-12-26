using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using Spine.Unity;
using UnityEngine;

public class RootStoryScript : MonoBehaviour
{
	public Transform[] PartyMember;

	public SkeletonAnimation[] PartyMember_SK;

	public Dialogue[] PartyMember_Dial;

	public EventObject[] PartyMember_EO;

	public DialogueTree[] PartyTrees;

	public SkeletonDataAsset[] PartySpines;

	public bool FirstTalkFlag_Phoenix;

	public bool FirstTalkFlag_PartyMember;

	public MapChange RedWildernessmap;

	public GameObject Exitobk;

	public Animator Achiveani;

	public List<GameObject> PartyTalkMark;

	private FriendShipCompleteUI fc;

	private List<Statistics_Character> NowChars = new List<Statistics_Character>();

	public static bool canreturn
	{
		get
		{
			foreach (Character item in PlayData.TSavedata.Party)
			{
				if (Misc.IsOriginPlaybleChar(item.KeyData) && !(item.KeyData == GDEItemKeys.Character_Azar) && !(item.KeyData == GDEItemKeys.Character_Phoenix) && !(item.KeyData == GDEItemKeys.Character_LucyC) && !SaveManager.NowData.statistics.GetCharData(item.KeyData).IsCrimsonDialogue)
				{
					return false;
				}
			}
			return true;
		}
	}

	private void Start()
	{
		Transform[] partyMember = PartyMember;
		for (int i = 0; i < partyMember.Length; i++)
		{
			partyMember[i].gameObject.SetActive(value: false);
		}
		for (int j = 0; j < PlayData.TSavedata.Party.Count; j++)
		{
			PartySpine(j, PlayData.TSavedata.Party[j].KeyData);
			NowChars.Add(SaveManager.NowData.statistics.GetCharData(PlayData.TSavedata.Party[j].KeyData));
			if (NowChars[j].IsCrimsonDialogue)
			{
				PartyTalkMark[j].SetActive(value: false);
			}
			else
			{
				PartyTalkMark[j].SetActive(value: true);
			}
		}
		if (SaveManager.NowData.storydata.MainStoryProgress >= 8 && !PlayData.TSavedata.IsReplay && RedWildernessmap != null)
		{
			Exitobk.SetActive(value: true);
		}
		else
		{
			Exitobk.SetActive(value: false);
		}
		Achiveani.Play("Story4_RootArchive");
	}

	private void Update()
	{
		if (!StageSystem.instance.CanNextStage && canreturn)
		{
			StageSystem.instance.CanNextStage = true;
		}
	}

	public void FlagPhoenix()
	{
		FirstTalkFlag_Phoenix = true;
		PlayData.IsSkip = false;
	}

	public void FlagPartyMember(int num)
	{
		Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(PlayData.TSavedata.Party[num].KeyData);
		PartyDialgoueEndDel(charData);
		charData.IsCrimsonDialogue = true;
		if (PlayData.TSavedata.Party[num].KeyData == "TW_Red")
		{
			Statistics_Character charData2 = SaveManager.NowData.statistics.GetCharData("TW_Blue");
			StartCoroutine(Co_DelayDialogueEndDel(charData2));
		}
		if (PlayData.TSavedata.Party[num].KeyData == "TW_Blue")
		{
			Statistics_Character charData3 = SaveManager.NowData.statistics.GetCharData("TW_Red");
			StartCoroutine(Co_DelayDialogueEndDel(charData3));
		}
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			if (NowChars[i].IsCrimsonDialogue)
			{
				PartyTalkMark[i].SetActive(value: false);
			}
			else
			{
				PartyTalkMark[i].SetActive(value: true);
			}
		}
	}

	private IEnumerator Co_DelayDialogueEndDel(Statistics_Character sc)
	{
		yield return new WaitUntil(() => fc == null);
		PartyDialgoueEndDel(sc);
		sc.IsCrimsonDialogue = true;
		for (int num = 0; num < PlayData.TSavedata.Party.Count; num++)
		{
			if (NowChars[num].IsCrimsonDialogue)
			{
				PartyTalkMark[num].SetActive(value: false);
			}
			else
			{
				PartyTalkMark[num].SetActive(value: true);
			}
		}
	}

	private void PartyDialgoueEndDel(Statistics_Character sc)
	{
		if (!sc.IsCrimsonDialogue)
		{
			fc = UIManager.InstantiateActiveAddressable(UIManager.inst.CompleteUI, AddressableLoadManager.ManageType.Stage).GetComponent<FriendShipCompleteUI>();
			fc.Init(sc);
		}
	}

	public void GoWilderness()
	{
		FieldSystem.instance.StartCoroutine(Co_Delay());
		RedWildernessmap.GoMapWhite();
	}

	private IEnumerator Co_Delay()
	{
		yield return new WaitForSeconds(1f);
		MasterAudio.PlaySound("RW_field");
	}

	public void PartySpine(int Num, string KeyData)
	{
		SkeletonDataAsset skeletonDataAsset = null;
		DialogueTree tree = null;
		if (KeyData == GDEItemKeys.Character_Azar || KeyData == GDEItemKeys.Character_Phoenix)
		{
			skeletonDataAsset = null;
		}
		else if (KeyData == GDEItemKeys.Character_ShadowPriest)
		{
			skeletonDataAsset = PartySpines[0];
			tree = PartyTrees[0];
		}
		else if (KeyData == GDEItemKeys.Character_MissChain)
		{
			skeletonDataAsset = PartySpines[1];
			tree = PartyTrees[1];
		}
		else if (KeyData == GDEItemKeys.Character_Hein)
		{
			skeletonDataAsset = PartySpines[2];
			tree = PartyTrees[2];
		}
		else if (KeyData == GDEItemKeys.Character_Queen)
		{
			skeletonDataAsset = PartySpines[3];
			tree = PartyTrees[3];
		}
		else if (KeyData == GDEItemKeys.Character_Ilya)
		{
			skeletonDataAsset = PartySpines[4];
			tree = PartyTrees[4];
		}
		else if (KeyData == GDEItemKeys.Character_Prime)
		{
			skeletonDataAsset = PartySpines[5];
			tree = PartyTrees[5];
		}
		else if (KeyData == GDEItemKeys.Character_Joey)
		{
			skeletonDataAsset = PartySpines[6];
			tree = PartyTrees[6];
		}
		else if (KeyData == GDEItemKeys.Character_Mement)
		{
			skeletonDataAsset = PartySpines[7];
			tree = PartyTrees[7];
		}
		else if (KeyData == GDEItemKeys.Character_Leryn)
		{
			skeletonDataAsset = PartySpines[8];
			tree = PartyTrees[8];
		}
		else if (KeyData == GDEItemKeys.Character_Lian)
		{
			skeletonDataAsset = PartySpines[9];
			tree = PartyTrees[9];
		}
		else if (KeyData == GDEItemKeys.Character_Momori)
		{
			skeletonDataAsset = PartySpines[10];
			tree = PartyTrees[10];
		}
		else if (KeyData == GDEItemKeys.Character_Control)
		{
			skeletonDataAsset = PartySpines[11];
			tree = PartyTrees[11];
		}
		else if (KeyData == GDEItemKeys.Character_Priest)
		{
			skeletonDataAsset = PartySpines[12];
			tree = PartyTrees[12];
		}
		else if (KeyData == GDEItemKeys.Character_SilverStein)
		{
			skeletonDataAsset = PartySpines[13];
			tree = PartyTrees[13];
		}
		else if (KeyData == GDEItemKeys.Character_Sizz)
		{
			skeletonDataAsset = PartySpines[14];
			tree = PartyTrees[14];
		}
		else if (KeyData == GDEItemKeys.Character_Trisha)
		{
			skeletonDataAsset = PartySpines[15];
			tree = PartyTrees[15];
		}
		else if (KeyData == GDEItemKeys.Character_TW_Red)
		{
			skeletonDataAsset = PartySpines[16];
			tree = PartyTrees[16];
		}
		else if (KeyData == GDEItemKeys.Character_TW_Blue)
		{
			skeletonDataAsset = PartySpines[17];
			tree = PartyTrees[17];
		}
		SaveManager.NowData.statistics.GetCharData(KeyData);
		if (skeletonDataAsset == null)
		{
			PartyMember[Num].gameObject.SetActive(value: false);
			return;
		}
		PartyMember_SK[Num].skeletonDataAsset = skeletonDataAsset;
		PartyMember_SK[Num].Initialize(overwrite: true);
		PartyMember_SK[Num].loop = true;
		PartyMember_EO[Num].TargetEvent.AddListener(delegate
		{
			CallSkipNotice();
		});
		PartyMember_Dial[Num].tree = tree;
		PartyMember_Dial[Num].DialogueEnd.AddListener(delegate
		{
			DialogueEndDel();
		});
		PartyMember[Num].gameObject.SetActive(value: true);
	}

	public void CallSkipNotice()
	{
		UIManager.FieldUIOff();
		UIManager.inst.CallSkipNotice(1f);
	}

	public void DialogueEndDel()
	{
		PlayData.IsSkip = false;
		UIManager.FieldUIOn();
	}

	private void OnDestroy()
	{
		FieldSystem.instance.Playercontrol.StopRun = false;
	}
}
