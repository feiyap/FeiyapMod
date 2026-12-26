using GameDataEditor;
using UnityEngine;

public class EndingChoiceScript : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public void ConversationOption1()
	{
		PlayData.IsSkip = false;
		bool flag = false;
		foreach (Character item in PlayData.TSavedata.Party)
		{
			if ((item.KeyData == GDEItemKeys.Character_TW_Red || item.KeyData == GDEItemKeys.Character_TW_Blue) && SaveManager.NowData.statistics.GetCharData(item.GetData.Key).FriendshipLV >= 3 && SaveManager.NowData.statistics.GetCharData(item.GetData.Key).IsCrimsonDialogue)
			{
				flag = true;
			}
			if (SaveManager.NowData.statistics.GetCharData(item.GetData.Key).FriendshipLV == 4)
			{
				flag = true;
				break;
			}
		}
		Dialogue.conversationOptionIsHide = !flag || !SaveManager.NowData.statistics.NormalEndingClear;
	}

	public void CallSkipNotice()
	{
		UIManager.inst.CallSkipNotice(1f);
	}

	public void ResetMasterAgree()
	{
		PlayData.TSavedata.MasterAgree = 0;
	}

	public void MasterAgree()
	{
		PlayData.TSavedata.MasterAgree = 1;
	}

	public void MasterDisagree()
	{
		PlayData.TSavedata.MasterAgree = 2;
	}
}
