using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PasswordWindow : ReplayBase
{
	public TextMeshProUGUI PlayerText;

	public TMP_InputField PlayerTextfield;

	public Button ApplyBtn;

	public Animator MyAni;

	public GameObject Password_Unlock;

	public GameObject DochiLove;

	public List<GameObject> DescImageList = new List<GameObject>();

	public RecordWindow RW;

	private void Start()
	{
		Init();
	}

	public void Init()
	{
		PlayerTextfield.onSubmit.AddListener(delegate
		{
			ApplyBtnClick();
		});
		PlayerTextfield.onValueChanged.AddListener(delegate(string word)
		{
			PlayerTextfield.text = Regex.Replace(word, "[^0-9a-zA-Z]", "");
		});
		PadLayout padLayout = new PadLayout
		{
			ColumnNum = 1,
			Index = 1,
			TargetType = typeof(Button),
			LayoutType = typeof(PasswordWindow),
			UseBox = false,
			CanChangeLayout = false
		};
		padLayout.Targets.Add(ApplyBtn.GetComponent<RectTransform>());
		Layouts.Add("ButtonLayout", padLayout);
		if (GamepadManager.IsLayoutMode)
		{
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(padLayout);
		}
	}

	private void Update()
	{
		if (PlayerTextfield.text != "")
		{
			ApplyBtn.interactable = true;
		}
		else
		{
			ApplyBtn.interactable = false;
		}
	}

	private void CheatEnable()
	{
		PlayerTextfield.text = "";
	}

	public void ApplyBtnClick()
	{
		switch (PlayerTextfield.text)
		{
		case "dochilove":
			CheatEnable();
			UIManager.InstantiateActive(DochiLove);
			break;
		case "1412":
		{
			CheatEnable();
			Password_Unlock component = UIManager.InstantiateActive(Password_Unlock).GetComponent<Password_Unlock>();
			if (SaveManager.NowData.unlockList.UnlockRecord.Contains("DreamData") || SaveManager.NowData.unlockList.UnlockRecord.Contains("MemoryData"))
			{
				component.MyText.text = ScriptLocalization.UI_StoryReplay_Password.UsedPassword;
				break;
			}
			SaveManager.NowData.unlockList.UnlockRecord.Add("DreamData");
			SaveManager.NowData.unlockList.UnlockRecord.Add("MemoryData");
			component.MyText.text = ScriptLocalization.UI_StoryReplay_Password.Unlock;
			RW.Init();
			break;
		}
		case "bluegoguma":
			EquipItem("bluegoguma", GDEItemKeys.Item_Equip_SweetPotato);
			return;
		case "winterflake":
			EquipItem("winterflake", GDEItemKeys.Item_Equip_HeartofIceSpirit);
			return;
		case "luckyzzang":
			EquipItem("luckyzzang", GDEItemKeys.Item_Equip_ArmletofGambler);
			return;
		case "godwatch":
			EquipItem("godwatch", GDEItemKeys.Item_Passive_OldHourglass);
			return;
		case "lovefoxxxx":
			EquipItem("lovefoxxxx", GDEItemKeys.Item_Equip_FoxOrb);
			return;
		case "all-in":
			EquipItem("all-in", GDEItemKeys.Item_Equip_StraightFlush);
			return;
		case "NKMASK!":
			EquipItem("NKMASK!", GDEItemKeys.Item_Equip_HalfMask);
			return;
		case "AI81sLamp":
			EquipItem("AI81sLamp", GDEItemKeys.Item_Passive_MagicLamp);
			return;
		case "QueenHuz":
			UnlockHuz("QueenHuz", GDEItemKeys.Character_Queen);
			return;
		default:
			MasterAudio.PlaySound("ArkSystemError");
			MyAni.SetTrigger("Wrong");
			break;
		}
		PlayerTextfield.Select();
	}

	public void EquipItem(string EventKey, string ItemKey)
	{
		if (!SaveManager.IsUnlock(EventKey))
		{
			UnlockWindow.ItemUnlock(ItemKey, codeunlock: true);
			SaveManager.NowData.unlockList.UnlockItems.Add(EventKey);
			SaveManager.NowData.SaveedKey = ItemKey;
			if (!SaveManager.IsUnlock(ItemKey))
			{
				SaveManager.NowData.unlockList.UnlockItems.Add(ItemKey);
			}
			if (!SaveManager.NowData.unlockList.FoundEquip.Contains(ItemKey))
			{
				SaveManager.NowData.unlockList.FoundEquip.Add(ItemKey);
			}
			SaveManager.savemanager.Save();
		}
		else
		{
			UIManager.InstantiateActive(Password_Unlock).GetComponent<Password_Unlock>().MyText.text = ScriptLocalization.UI_SmallUI.CodeIsUnlocked;
		}
	}

	public void UnlockHuz(string EventKey, string CharacterKey)
	{
		if (!SaveManager.IsUnlock(EventKey, SaveManager.NowData.unlockList.UnlockCharacter))
		{
			UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Huz, SaveManager.NowData.unlockList.UnlockCharacter, CharacterKey, igdifficulty: true, character: true);
			SaveManager.savemanager.Save();
		}
		else
		{
			UIManager.InstantiateActive(Password_Unlock).GetComponent<Password_Unlock>().MyText.text = ScriptLocalization.UI_SmallUI.CodeIsUnlocked;
		}
	}

	public void ResetAni()
	{
		MyAni.SetTrigger("Idle");
		PlayerTextfield.Select();
		PlayerTextfield.text = "";
		foreach (GameObject descImage in DescImageList)
		{
			descImage.SetActive(value: false);
		}
		StartCoroutine(DescAniCo());
	}

	private IEnumerator DescAniCo()
	{
		DescImageList[0].SetActive(value: true);
		yield return new WaitForSeconds(1.5f);
		DescImageList[1].SetActive(value: true);
		yield return new WaitForSeconds(1.5f);
		DescImageList[2].SetActive(value: true);
	}
}
