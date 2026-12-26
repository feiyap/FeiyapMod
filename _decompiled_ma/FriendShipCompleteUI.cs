using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FriendShipCompleteUI : UI
{
	public List<Image> IconList = new List<Image>();

	public List<Image> UpIconList = new List<Image>();

	private float time = 1f;

	public bool On;

	private CampUI camp;

	public TextMeshProUGUI SubTitle;

	public CanvasGroup PressAnyKey;

	public CanvasGroup NormalAlpha;

	public CanvasGroup MaxAlpha;

	public FriendShipUI Main;

	public Animator MyAni;

	public List<GameObject> LineDisableObjList;

	private bool PressStart;

	public void SetOn()
	{
		On = true;
	}

	public void Init(Statistics_Character sc, CampUI _camp)
	{
		_ = sc.FriendshipLV;
		SubTitle.text = new GDECharacterData(sc.CharKey).name + ScriptLocalization.UI_FriendShip_GetFriendShip.SubTitle;
		camp = _camp;
		if (sc.FriendshipLV == 3)
		{
			_ = sc.IsCrimsonDialogue;
		}
		else
			_ = 0;
		sc.FriendshipAmount = 0;
		sc.FriendshipLV++;
		List<string> dataKeys = new List<string>();
		int num = 0;
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character, out dataKeys);
		foreach (string item in dataKeys)
		{
			if (Misc.IsOriginPlaybleChar(item))
			{
				if (SaveManager.NowData.statistics.GetCharData(item).FriendshipLV < 3)
				{
					break;
				}
				num++;
			}
		}
		if (num >= 20 && SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[38]);
		}
		if (sc.FriendshipLV >= 3)
		{
			sc.FriendshipLV = 3;
		}
		MyAni.Play("Level" + sc.FriendshipLV);
		if ((bool)camp)
		{
			camp.MainCampScript.FriendShip = true;
		}
		SaveManager.savemanager.Save();
	}

	public void Init(Statistics_Character sc)
	{
		int friendshipLV = sc.FriendshipLV;
		LineDisableObjList.ForEach(delegate(GameObject v)
		{
			v.SetActive(value: false);
		});
		SubTitle.text = ScriptLocalization.UI_FriendShip_GetFriendShip.RedTitle;
		for (int num = 0; num < IconList.Count; num++)
		{
			bool flag = false;
			if (num < friendshipLV)
			{
				flag = true;
			}
			IconList[num].enabled = flag;
		}
		MyAni.Play("Line_Animation");
	}

	private IEnumerator Co_Delay(int Level)
	{
		bool FadeOn = false;
		GetComponent<CanvasGroup>().DOFade(1f, time).OnComplete(delegate
		{
			FadeOn = true;
		});
		foreach (Image icon in IconList)
		{
			icon.gameObject.SetActive(value: false);
		}
		foreach (Image upIcon in UpIconList)
		{
			upIcon.gameObject.SetActive(value: false);
		}
		for (int num = 0; num <= Level; num++)
		{
			IconList[num].gameObject.SetActive(value: true);
		}
		IconList[Level].color = new Color(1f, 1f, 1f, 0f);
		UpIconList[Level].color = new Color(1f, 1f, 1f, 0f);
		yield return new WaitUntil(() => FadeOn);
		yield return new WaitForSeconds(1f);
		UpIconList[Level].gameObject.SetActive(value: true);
		UpIconList[Level].DOFade(1f, time);
		UpIconList[Level].GetComponent<RectTransform>().DOAnchorPos(Vector2.zero, time).OnComplete(delegate
		{
			IconList[Level].color = new Color(1f, 1f, 1f, 1f);
			UpIconList[Level].DOFade(0f, 1f).OnComplete(delegate
			{
				On = true;
				PressAnyKey.DOFade(1f, 1f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
			});
		});
	}

	public void MaxLevel(string KeyData)
	{
		SubTitle.text = new GDECharacterData(KeyData).name + ScriptLocalization.UI_FriendShip_GetFriendShip.SubTitle;
		foreach (Image icon in IconList)
		{
			icon.gameObject.SetActive(value: true);
		}
		foreach (Image upIcon in UpIconList)
		{
			upIcon.gameObject.SetActive(value: false);
		}
		SaveManager.NowData.statistics.GetCharData(KeyData).FriendshipLV = 4;
		MyAni.Play("Level4");
		List<string> dataKeys = new List<string>();
		int num = 0;
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character, out dataKeys);
		foreach (string item in dataKeys)
		{
			if (SaveManager.NowData.statistics.GetCharData(item).FriendshipLV >= 4)
			{
				num++;
			}
		}
		if (num >= 19 && SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[39]);
		}
	}

	private IEnumerator Co_MaxLevel(string KeyData)
	{
		bool FadeOn = false;
		foreach (Image icon in IconList)
		{
			icon.gameObject.SetActive(value: true);
		}
		foreach (Image upIcon in UpIconList)
		{
			upIcon.gameObject.SetActive(value: false);
		}
		GetComponent<CanvasGroup>().DOFade(1f, time).OnComplete(delegate
		{
			FadeOn = true;
		});
		yield return new WaitUntil(() => FadeOn);
		MyAni.Play("Level4");
	}

	private void Update()
	{
		if (GamepadManager.IsPad)
		{
			GamepadManager.LayoutStop = true;
			GamepadManager.IsLayoutMode = false;
		}
		if (!On)
		{
			return;
		}
		if (!PressStart)
		{
			PressStart = true;
			PressAnyKey.DOFade(1f, 1f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
		}
		if (Input.anyKeyDown)
		{
			On = false;
			GetComponent<CanvasGroup>().DOFade(0f, time * 0.5f).OnComplete(delegate
			{
				SelfDestroy();
			});
		}
		if (GamepadManager.IsPadKeyDown)
		{
			On = false;
			GetComponent<CanvasGroup>().DOFade(0f, time * 0.5f).OnComplete(delegate
			{
				SelfDestroy();
			});
		}
	}

	public override void SelfDestroy()
	{
		GamepadManager.LayoutStop = false;
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
		}
		UIManager.FieldUIOn();
		if (SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[32]);
		}
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character, out dataKeys);
		int num = 0;
		foreach (string item in dataKeys)
		{
			if (num >= 5)
			{
				break;
			}
			if (SaveManager.NowData.statistics.GetCharData(item).FriendshipLV >= 3)
			{
				num++;
			}
		}
		if (num >= 1 && SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[33]);
		}
		if (num >= 5)
		{
			UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Momori, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_Momori, igdifficulty: true, character: true);
			if (SteamManager.Initialized)
			{
				SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[34]);
			}
		}
		if (!SaveManager.NowData.unlockList.UnlockRecord.Contains(ScriptRecordLocalization.RecordKeys.StoryOfMyLife_Key) && SaveManager.NowData.statistics.GetCharData("Phoenix").FriendshipLV >= 4)
		{
			UnlockWindow.RecordUnlock(ScriptRecordLocalization.RecordKeys.StoryOfMyLife_Key);
		}
		SaveManager.savemanager.Save();
		if ((bool)camp)
		{
			camp.CampUIOn();
		}
		if ((bool)Main)
		{
			Main.Delete();
		}
		base.SelfDestroy();
	}
}
