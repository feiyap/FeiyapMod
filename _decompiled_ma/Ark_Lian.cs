using GameDataEditor;
using UnityEngine;

public class Ark_Lian : MonoBehaviour
{
	public Dialogue ArkNomal;

	public Dialogue ArkTutorial;

	public Dialogue ArkTutorialAfter;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Active()
	{
		if (SaveManager.IsUnlock(GDEItemKeys.Character_Lian, SaveManager.NowData.unlockList.UnlockCharacter))
		{
			ArkNomal.Activate();
		}
		else if (!SaveManager.NowData.LianTutorialBook)
		{
			ArkTutorial.Activate();
		}
		else
		{
			ArkTutorialAfter.Activate();
		}
	}

	public void SkillBook()
	{
		SaveManager.NowData.TimeMoney -= 8;
		SaveManager.NowData.LianTutorialBook = true;
	}

	public void NeedCredit()
	{
		if (SaveManager.NowData.TimeMoney < 8)
		{
			Dialogue.conversationOptionIsDisabled = true;
		}
	}
}
