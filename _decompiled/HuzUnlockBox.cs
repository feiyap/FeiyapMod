using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class HuzUnlockBox : MonoBehaviour
{
	public Dialogue HuzUnlockDial;

	public BoxCollider2D Box;

	private bool Unlocked;

	private void Start()
	{
		if (SaveManager.NowData.unlockList.UnlockCharacter.Find((string a) => a == GDEItemKeys.Character_Queen) != null)
		{
			Unlocked = true;
		}
	}

	private void Update()
	{
		if (Unlocked && Box.enabled)
		{
			Box.enabled = false;
		}
	}

	public void NeedGold()
	{
		if (PlayData.TSavedata._Gold < 500)
		{
			Dialogue.conversationOptionIsDisabled = true;
		}
	}

	public void Active()
	{
		if (SaveManager.NowData.unlockList.UnlockCharacter.Find((string a) => a == GDEItemKeys.Character_Queen) == null)
		{
			HuzUnlockDial.Activate();
		}
		else
		{
			Unlocked = true;
		}
	}

	public void Gold()
	{
		MasterAudio.PlaySound("Coins");
		PlayData.TSavedata._Gold -= 500;
		SaveManager.NowData.HuzUnlockGold += 500;
		if (SaveManager.NowData.HuzUnlockGold >= 5000)
		{
			UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Huz, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_Queen, igdifficulty: true, character: true);
			Unlocked = true;
		}
	}
}
