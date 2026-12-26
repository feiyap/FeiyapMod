using System;
using System.Collections;
using System.Collections.Generic;
using ChronoArkMod;
using DG.Tweening;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StartPartySelect : UI
{
	public GameObject CharSelect;

	public Transform Align;

	public TextMeshProUGUI Name;

	public Image Role;

	public Sprite RoleB_DPS;

	public Sprite RoleB_Tank;

	public Sprite RoleB_Sup;

	public Sprite Role_DPS;

	public Sprite Role_Tank;

	public Sprite Role_Sup;

	public Sprite Lock;

	public TextMeshProUGUI ClearText;

	public TextMeshProUGUI Desc;

	public TextMeshProUGUI PassiveName;

	public Button InputButton;

	public Transform Illust;

	public Transform IllustView;

	public Image PassiveImage;

	public Animator InfoAni;

	public GameObject StartButton;

	public InventoryManager SavedItem;

	public List<GDECharacterData> Chars = new List<GDECharacterData>();

	public GameObject BGBlack;

	public SelectedAlly[] Selected;

	public Transform Apll;

	public Transform RecruitBtn;

	public Transform CancelBtn;

	public Transform SpecialApplyBtn;

	public TextMeshProUGUI PartySelectDesc;

	public PassivePreview ppreview;

	public int NowSelectedVIew = -1;

	public string NowSelectedName = "";

	public GameObject SelectDifficulty;

	public Image CasualButton;

	public Image OriginButton;

	public Image OriginNButton;

	public Sprite Canclebt;

	public Sprite Selectbt;

	public int SelectNum;

	public GameObject FullIllustView;

	[HideInInspector]
	public int Locked;

	private Camp isCamp;

	public Animator IllustViewAni;

	public GameObject CasualObject;

	public GameObject ExpertObject;

	public GameObject ModeSelectObject;

	public GameObject HopeModeView;

	public GameObject NomalModeView;

	public Sprite Btn_Normal_Normal;

	public Sprite Btn_Expert_Normal;

	public Sprite Btn_NonChoice;

	public Sprite BtnNormalSprite;

	public Sprite BtnClickSprite;

	public Image OriginSelect;

	public Image OriginNSelect;

	public Image SkillViewLineEffect;

	public Image SkillViewEffect;

	public GameObject CollectionPrefab;

	public GameObject CharAlignBG;

	public int NowShowNum = -1;

	public GameObject Rule_Obj;

	public Image Rule_BG;

	public Sprite Rule_Normal;

	public Sprite Rule_Over;

	public RectTransform Rule_Arrow;

	public Image Rule_ArrowNormal;

	public Image Rule_ArrowOver;

	public TextMeshProUGUI Rule_Name;

	public Image Rule_Icon;

	public GameObject StoryModeObj;

	public List<CharacterButton> CBList = new List<CharacterButton>();

	private static Vector2 orisize = new Vector2(0f, 0f);

	public void IllustViewOn()
	{
		IllustViewAni.SetBool("On", value: true);
	}

	public void IllustViewOff()
	{
		IllustViewAni.SetBool("On", value: false);
	}

	public void SelectOrigin()
	{
		MasterAudio.PlaySound("SE_ClickButton");
		SaveManager.NowData.GameOptions.Difficulty = 0;
		OriginNButton.sprite = Canclebt;
		CasualButton.sprite = Canclebt;
		OriginButton.sprite = Selectbt;
		CasualObject.SetActive(value: false);
		ExpertObject.SetActive(value: false);
		PlayData.AP = 3;
		OriginButton.sprite = Btn_Normal_Normal;
		OriginButton.GetComponent<CanvasGroup>().alpha = 1f;
		OriginSelect.sprite = BtnClickSprite;
		OriginNButton.sprite = Btn_NonChoice;
		OriginNButton.GetComponent<CanvasGroup>().alpha = 0.5f;
		OriginNSelect.sprite = BtnNormalSprite;
		OriginSelect.SetNativeSize();
		OriginNSelect.SetNativeSize();
	}

	public void SelectCasual()
	{
		MasterAudio.PlaySound("SE_ClickButton");
		SaveManager.NowData.GameOptions.Difficulty = 1;
		OriginNButton.sprite = Canclebt;
		CasualButton.sprite = Selectbt;
		OriginButton.sprite = Canclebt;
		CasualObject.SetActive(value: true);
		ExpertObject.SetActive(value: false);
		PlayData.AP = 3;
	}

	public void SelectOriginN()
	{
		MasterAudio.PlaySound("SE_ClickButton");
		SaveManager.NowData.GameOptions.Difficulty = 2;
		OriginNButton.sprite = Selectbt;
		OriginButton.sprite = Canclebt;
		CasualButton.sprite = Canclebt;
		CasualObject.SetActive(value: false);
		ExpertObject.SetActive(value: true);
		PlayData.AP = 3;
		OriginNButton.sprite = Btn_Expert_Normal;
		OriginNButton.GetComponent<CanvasGroup>().alpha = 1f;
		OriginNSelect.sprite = BtnClickSprite;
		OriginButton.sprite = Btn_NonChoice;
		OriginButton.GetComponent<CanvasGroup>().alpha = 0.5f;
		OriginSelect.sprite = BtnNormalSprite;
		OriginSelect.SetNativeSize();
		OriginNSelect.SetNativeSize();
	}

	public void ExitButton()
	{
		ToolTipWindow.ToolTipDestroy();
	}

	public void OriginNExitButton()
	{
		ToolTipWindow.ToolTipDestroy();
		if (SaveManager.NowData.GameOptions.Difficulty != 2)
		{
			OriginNButton.color = new Color(1f, 1f, 1f, 1f);
			OriginNButton.sprite = Btn_NonChoice;
			OriginNButton.GetComponent<CanvasGroup>().alpha = 0.5f;
		}
	}

	public void OriginExitButton()
	{
		ToolTipWindow.ToolTipDestroy();
		if (SaveManager.NowData.GameOptions.Difficulty != 0)
		{
			OriginButton.color = new Color(1f, 1f, 1f, 1f);
			OriginButton.sprite = Btn_NonChoice;
			OriginButton.GetComponent<CanvasGroup>().alpha = 0.5f;
		}
	}

	public void OriginNEnter()
	{
		ToolTipWindow.NewToolTip(SelectDifficulty.transform, ScriptLocalization.UI_SelectParty.OriginDesc, 800, Vector2.zero, Vector2.zero, Vector2.zero);
		if (SaveManager.NowData.GameOptions.Difficulty != 2)
		{
			OriginNButton.sprite = Btn_Expert_Normal;
			OriginNButton.color = new Color(1f, 1f, 1f, 0.5f);
			OriginNButton.GetComponent<CanvasGroup>().alpha = 1f;
		}
	}

	public void OriginEnter()
	{
		ToolTipWindow.NewToolTip(SelectDifficulty.transform, ScriptLocalization.UI_SelectParty.NomalDesc, 800, Vector2.zero, Vector2.zero, Vector2.zero);
		if (SaveManager.NowData.GameOptions.Difficulty != 0)
		{
			OriginButton.sprite = Btn_Normal_Normal;
			OriginButton.color = new Color(1f, 1f, 1f, 0.5f);
			OriginButton.GetComponent<CanvasGroup>().alpha = 1f;
		}
	}

	public void CasualEnter()
	{
		ToolTipWindow.NewToolTip(SelectDifficulty.transform, ScriptLocalization.UI_SelectParty.CasualDesc, 800, Vector2.zero, Vector2.zero, Vector2.zero);
	}

	public void SetPlayMode(int mode)
	{
		if (mode == (int)PlayData.TSavedata.NowPlayMode)
		{
			return;
		}
		PlayData.TSavedata.NowPlayMode = (EPlayMode)mode;
		if (Selected != null && Selected.Length != 0)
		{
			SelectedAlly[] selected = Selected;
			foreach (SelectedAlly selectedAlly in selected)
			{
				if (selectedAlly.CharacterNum != -1)
				{
					selectedAlly.OutPut();
				}
			}
		}
		CBList.Clear();
		Init(2, 0);
	}

	public override void Start()
	{
	}

	public void Update()
	{
		CasualButton.gameObject.SetActive(value: false);
		bool flag = false;
		for (int i = Locked; i < Selected.Length; i++)
		{
			if (Selected[i].CharacterNum == NowSelectedVIew)
			{
				flag = true;
			}
		}
		if (flag)
		{
			InputButton.interactable = false;
		}
		else
		{
			InputButton.interactable = true;
		}
		for (int j = Locked; j < Selected.Length; j++)
		{
			if (Selected[j].CharacterNum == -1)
			{
				Apll.gameObject.SetActive(value: false);
				RecruitBtn.gameObject.SetActive(value: true);
				break;
			}
			Apll.gameObject.SetActive(value: true);
			RecruitBtn.gameObject.SetActive(value: false);
		}
		if (PlayData.SpalcialRule == GDEItemKeys.SpecialRule_SR_QuickStart && PlayData.TSavedata.StageNum == 0)
		{
			Apll.gameObject.SetActive(value: false);
			RecruitBtn.gameObject.SetActive(value: false);
			SpecialApplyBtn.gameObject.SetActive(value: true);
			PartySelectDesc.transform.parent.gameObject.SetActive(value: false);
			CancelBtn.gameObject.SetActive(value: false);
		}
		HopeModeView.SetActive(value: false);
		NomalModeView.SetActive(value: false);
		if (SaveManager.NowData.GameOptions.CasualMode)
		{
			HopeModeView.SetActive(value: true);
			Rule_Obj.SetActive(value: false);
		}
		else
		{
			NomalModeView.SetActive(value: true);
		}
		int num = Locked;
		int num2 = 0;
		for (int k = 0; k < Selected.Length; k++)
		{
			if (Selected[k].CharacterNum != -1)
			{
				num++;
			}
			if (Selected[k].gameObject.activeSelf)
			{
				num2++;
			}
		}
		string partySelectDesc = ScriptLocalization.UI_SelectParty.PartySelectDesc;
		partySelectDesc = partySelectDesc.Replace("&a", num.ToString());
		PartySelectDesc.text = partySelectDesc.Replace("&b", num2.ToString());
		if (num == Locked)
		{
			CancelBtn.GetComponent<Button>().interactable = false;
		}
		else
		{
			CancelBtn.GetComponent<Button>().interactable = true;
		}
	}

	public void Init(int select, int locked, Camp CampEvent = null)
	{
		UnlockWindow.ChallengeUnlock();
		if (SaveManager.NowData.OpenChallenge)
		{
			Rule_Obj.SetActive(value: true);
			if (SaveManager.NowData.storydata.MainStoryProgress >= 9 && PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode)
			{
				Rule_Obj.SetActive(value: false);
				StoryModeObj.SetActive(value: true);
			}
		}
		else
		{
			Rule_Obj.SetActive(value: false);
		}
		if (SaveManager.NowData.storydata.MainStoryProgress < 9 || PlayData.TSavedata.NowPlayMode == EPlayMode.FreeMode)
		{
			StoryModeObj.SetActive(value: false);
		}
		else if (PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode)
		{
			PlayData.SpalcialRule = null;
			PlayData.TSavedata.SpRule = null;
		}
		PickSetting pickSetting = new PickSetting();
		if (select == 2)
		{
			GDESpecialRuleData gDESpecialRuleData = new GDESpecialRuleData(PlayData.SpalcialRule);
			if (!string.IsNullOrEmpty(PlayData.SpalcialRule))
			{
				SpecialRule specialRule = null;
				Type type = ModManager.GetType(PlayData.SpalcialRule);
				if (type == null && !string.IsNullOrEmpty(gDESpecialRuleData.SubClassName))
				{
					type = ModManager.GetType("Curse.", gDESpecialRuleData.SubClassName);
				}
				if (type != null)
				{
					specialRule = (SpecialRule)Activator.CreateInstance(type);
				}
				else
				{
					Debug.LogError("특별규칙 이름 찾을 수 없음 : " + PlayData.SpalcialRule);
				}
				if (specialRule != null)
				{
					PlayData.TSavedata.SpRule = specialRule;
					AddressableLoadManager.LoadAsyncAction(gDESpecialRuleData.Icon_Path, AddressableLoadManager.ManageType.Stage, Rule_Icon);
					Rule_Icon.gameObject.SetActive(value: true);
					Rule_Name.text = gDESpecialRuleData.Name;
					ModeSelectObject.SetActive(value: false);
				}
			}
			else
			{
				Rule_Icon.gameObject.SetActive(value: false);
				Rule_Name.text = "";
				PlayData.TSavedata.SpRule = null;
				ModeSelectObject.SetActive(value: true);
			}
		}
		if (PlayData.TSavedata.SpRule != null)
		{
			pickSetting = PlayData.TSavedata.SpRule.PickSetting();
			PlayData.TSavedata.SpRule.PSetting = pickSetting;
			foreach (string item2 in pickSetting.BanCharacter)
			{
				PlayData.TSavedata.DonAliveChars.Add(item2);
			}
		}
		Locked = locked;
		SelectNum = select;
		SelectedAlly[] array = new SelectedAlly[select + locked];
		if (select == 2 && PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.PSetting.MaxParty == 1)
		{
			Selected[1].gameObject.SetActive(value: false);
			array = new SelectedAlly[1];
		}
		if (select == 1)
		{
			ModeSelectObject.SetActive(value: false);
		}
		if (!SaveManager.NowData.TutorialEnd)
		{
			ModeSelectObject.SetActive(value: false);
		}
		if (CampEvent != null)
		{
			isCamp = CampEvent;
			Rule_Obj.SetActive(value: false);
			StoryModeObj.SetActive(value: false);
			UIManager.inst.PartyInven.gameObject.SetActive(value: false);
			FieldSystem.instance.MainUICanvas.gameObject.SetActive(value: false);
			CharAlignBG.SetActive(value: true);
			BGBlack.SetActive(value: false);
		}
		for (int i = 0; i < Selected.Length; i++)
		{
			if (i >= select + Locked)
			{
				Selected[i].gameObject.SetActive(value: false);
			}
		}
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = Selected[j];
		}
		Selected = array;
		for (int k = 0; k < Selected.Length; k++)
		{
			Selected[k].Main = this;
			if (Locked > k)
			{
				Selected[k].InitLock(k);
			}
		}
		ChildClear.Clear(Align);
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character, out dataKeys);
		foreach (string item3 in dataKeys)
		{
			SaveManager.NowData.statistics.GetCharData(item3);
		}
		Chars.Clear();
		if (select >= 2)
		{
			if (!string.IsNullOrEmpty(SaveManager.NowData.SaveedKey))
			{
				SavedItem.gameObject.SetActive(value: true);
				List<ItemBase> list = new List<ItemBase>();
				ItemBase item = ItemBase.GetItem(SaveManager.NowData.SaveedKey);
				list.Add(item);
				SavedItem.CreateInven(list);
			}
			foreach (string i2 in dataKeys)
			{
				GDECharacterData gDECharacterData = new GDECharacterData(i2);
				if (!gDECharacterData.Off && pickSetting.BanCharacter.Find((string a) => a == i2) == null)
				{
					Chars.Add(gDECharacterData);
				}
			}
			for (int num = 0; num < Chars.Count; num++)
			{
				CharacterButton component = UnityEngine.Object.Instantiate(CharSelect, Align).GetComponent<CharacterButton>();
				component.Init(this, Chars[num], num);
				component.Index = num;
				if (SaveManager.NowData.storydata.GetStory8orBook && string.IsNullOrEmpty(PlayData.SpalcialRule) && Chars[num].Key == GDEItemKeys.Character_Azar)
				{
					component.AzarGlitch.SetActive(value: true);
					component.Role.gameObject.SetActive(value: false);
					component.ClearBar.gameObject.SetActive(value: false);
					component.ClearBG.gameObject.SetActive(value: false);
					component.FaceTrans.gameObject.SetActive(value: false);
				}
				CBList.Add(component);
			}
			int num2 = 20 - Chars.Count;
			for (int num3 = 0; num3 < num2; num3++)
			{
				UnityEngine.Object.Instantiate(CharSelect, Align).GetComponent<CharacterButton>().Init(this, null, 100);
			}
			SelectDifficulty.SetActive(value: true);
			if (SaveManager.NowData.GameOptions.Difficulty == 1)
			{
				SelectCasual();
			}
			else if (SaveManager.NowData.GameOptions.Difficulty == 2)
			{
				SelectOriginN();
			}
			else
			{
				SelectOrigin();
			}
		}
		else if (select == 1)
		{
			SelectDifficulty.SetActive(value: false);
			List<GDECharacterData> list2 = new List<GDECharacterData>();
			foreach (string i3 in dataKeys)
			{
				if (!(i3 != GDEItemKeys.Character_TW_Blue) || !(i3 != GDEItemKeys.Character_TW_Red))
				{
					continue;
				}
				GDECharacterData gDECharacterData2 = new GDECharacterData(i3);
				if (PlayData.TSavedata.DonAliveChars.Find((string d) => d == i3) == null && !gDECharacterData2.Off)
				{
					if (!gDECharacterData2.Lock)
					{
						list2.Add(gDECharacterData2);
					}
					else if (gDECharacterData2.Lock && SaveManager.IsUnlock(gDECharacterData2.Key, SaveManager.NowData.unlockList.UnlockCharacter))
					{
						list2.Add(gDECharacterData2);
					}
				}
			}
			int num4 = 3;
			if (SaveManager.IsUnlock(GDEItemKeys.ArkUpgrade_RecruitSlot))
			{
				num4 = 4;
			}
			for (int num5 = 0; num5 < num4; num5++)
			{
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				if (num5 == 0)
				{
					flag = true;
					flag2 = true;
					flag3 = true;
					foreach (Character item4 in PlayData.TSavedata.Party)
					{
						if (item4.GetData.Role.Key == GDEItemKeys.CharRole_Role_DPS)
						{
							flag2 = false;
						}
						if (item4.GetData.Role.Key == GDEItemKeys.CharRole_Role_Support)
						{
							flag = false;
						}
						if (item4.GetData.Role.Key == GDEItemKeys.CharRole_Role_Tank)
						{
							flag3 = false;
						}
					}
				}
				if (SaveManager.NowData.storydata.MainStoryProgress >= 8 && PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode && string.IsNullOrEmpty(PlayData.SpalcialRule))
				{
					for (int num6 = 0; num6 < list2.Count; num6++)
					{
						if (list2[num6].Key == "Azar" || list2[num6].Key == "Phoenix")
						{
							list2.Remove(list2[num6]);
						}
					}
				}
				if (SaveManager.NowData.storydata.MainStoryProgress == 7 && string.IsNullOrEmpty(PlayData.SpalcialRule))
				{
					for (int num7 = 0; num7 < list2.Count; num7++)
					{
						if (list2[num7].Key == "Azar")
						{
							list2.Remove(list2[num7]);
						}
					}
				}
				if (list2.Count == 0)
				{
					continue;
				}
				GDECharacterData gDECharacterData3 = list2.Random();
				if (flag)
				{
					List<GDECharacterData> list3 = new List<GDECharacterData>();
					foreach (GDECharacterData item5 in list2)
					{
						if (item5.Role.Key == GDEItemKeys.CharRole_Role_Support)
						{
							list3.Add(item5);
						}
					}
					if (list3.Count != 0)
					{
						gDECharacterData3 = list3.Random();
					}
				}
				else if (flag2)
				{
					List<GDECharacterData> list4 = new List<GDECharacterData>();
					foreach (GDECharacterData item6 in list2)
					{
						if (item6.Role.Key == GDEItemKeys.CharRole_Role_DPS)
						{
							list4.Add(item6);
						}
					}
					if (list4.Count != 0)
					{
						gDECharacterData3 = list4.Random();
					}
				}
				else if (flag3)
				{
					List<GDECharacterData> list5 = new List<GDECharacterData>();
					foreach (GDECharacterData item7 in list2)
					{
						if (item7.Role.Key == GDEItemKeys.CharRole_Role_Tank)
						{
							list5.Add(item7);
						}
					}
					if (list5.Count != 0)
					{
						gDECharacterData3 = list5.Random();
					}
				}
				CharacterButton component2 = UnityEngine.Object.Instantiate(CharSelect, Align).GetComponent<CharacterButton>();
				Chars.Add(gDECharacterData3);
				component2.Init(this, gDECharacterData3, num5);
				component2.Index = num5;
				CBList.Add(component2);
				list2.Remove(gDECharacterData3);
			}
		}
		if (select == 2 && PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.PSetting.MaxParty == 1)
		{
			select = 1;
		}
		if (SaveManager.NowData.storydata.GetStory8orBook && string.IsNullOrEmpty(PlayData.SpalcialRule))
		{
			for (int num8 = 0; num8 < CBList.Count; num8++)
			{
				if (CBList[num8].CharName == GDEItemKeys.Character_Phoenix)
				{
					CBList[num8].gameObject.SetActive(value: false);
					break;
				}
			}
		}
		if (PlayData.TSavedata.StageNum != 0)
		{
			Rule_Obj.SetActive(value: false);
			ModeSelectObject.SetActive(value: false);
			SelectDifficulty.SetActive(value: false);
			StoryModeObj.SetActive(value: false);
		}
		if (PlayData.SpalcialRule == GDEItemKeys.SpecialRule_SR_QuickStart)
		{
			if (PlayData.TSavedata.StageNum == 0)
			{
				ChildClear.Clear(Align);
				SelectedAlly[] selected = Selected;
				for (int num9 = 0; num9 < selected.Length; num9++)
				{
					selected[num9].gameObject.SetActive(value: false);
				}
			}
			else
			{
				for (int num10 = 0; num10 < Align.childCount; num10++)
				{
					if (Align.GetChild(num10).GetComponent<CharacterButton>().Unknow)
					{
						Align.GetChild(num10).gameObject.SetActive(value: false);
					}
				}
			}
		}
		int childCount = Align.childCount;
		if (orisize.x == 0f && orisize.y == 0f)
		{
			orisize = Align.GetComponent<RectTransform>().sizeDelta;
		}
		float num11 = 2f / (float)Math.Ceiling(Math.Sqrt((float)childCount / 5f));
		if (num11 >= 1f)
		{
			num11 = 1f;
		}
		Align.localScale = new Vector3(num11, num11, 0f);
		Align.GetComponent<RectTransform>().sizeDelta = orisize / num11;
	}

	public void Apply(bool QuickRestart)
	{
		MasterAudio.PlaySound("SE_ClickButton");
		if (SelectNum >= 2)
		{
			PickSetting pickSetting = new PickSetting();
			if (PlayData.TSavedata.SpRule != null)
			{
				pickSetting = PlayData.TSavedata.SpRule.PickSetting();
				PlayData.TSavedata.SpRule.PSetting = pickSetting;
				foreach (string item2 in pickSetting.BanCharacter)
				{
					PlayData.TSavedata.DonAliveChars.Add(item2);
				}
			}
			PlayData.TSavedata.Party.Clear();
			PlayData.TSavedata.LucyInfo = new Character();
			PlayData.TSavedata.LucyInfo.LucyInit();
			PlayData.TSavedata.DonAliveChars.Clear();
			PlayData.TSavedata.LucySkills.Clear();
			PlayData.TSavedata.LucySkills.Add(SaveManager.NowData._lucyBasicSkillKey);
			PlayData.TSavedata.LucySkillList_Legendary.Add(SaveManager.NowData._lucyBasicSkillKey);
			PlayData.TSavedata.IdentifyItems.Add(GDEItemKeys.Item_Scroll_Scroll_Identify);
			if (SaveManager.Difficalty != 2)
			{
				PlayData.TSavedata.IdentifyItems.Add(GDEItemKeys.Item_Scroll_Scroll_Uncurse);
				PlayData.TSavedata.IdentifyItems.Add(GDEItemKeys.Item_Scroll_Scroll_Midas);
				PlayData.TSavedata.PassiveList.Add(GDEItemKeys.Item_Passive_CursedMask);
			}
			if (SelectNum == 4)
			{
				int num = -1;
				int num2 = -1;
				foreach (CharacterButton cB in CBList)
				{
					if (cB.CharName == GDEItemKeys.Character_TW_Red)
					{
						num = cB.MyNum;
						break;
					}
				}
				for (int i = 1; i < SelectNum; i++)
				{
					if (Selected[i].CharacterNum == num)
					{
						num2 = i;
						break;
					}
				}
				if (num2 != -1)
				{
					List<SelectedAlly> list = new List<SelectedAlly>();
					List<SelectedAlly> list2 = new List<SelectedAlly>();
					SelectedAlly[] selected = Selected;
					foreach (SelectedAlly item in selected)
					{
						list2.Add(item);
					}
					list.Add(list2[num2]);
					list.Add(list2[num2 + 1]);
					list2.RemoveAt(num2 + 1);
					list2.RemoveAt(num2);
					list.Add(list2[0]);
					list.Add(list2[1]);
					for (int k = 0; k < Selected.Length; k++)
					{
						Selected[k] = list[k];
					}
					list.Clear();
					list2.Clear();
				}
			}
		}
		if (QuickRestart)
		{
			FieldSystem.PartyAdd(new GDECharacterData(PlayData.TSavedata.LastPickChar1));
			FieldSystem.PartyAdd(new GDECharacterData(PlayData.TSavedata.LastPickChar2));
		}
		else
		{
			for (int l = Locked; l < Selected.Length; l++)
			{
				if (isCamp != null)
				{
					isCamp.NewParty = Chars[Selected[l].CharacterNum];
					isCamp.UIObject.CampUIOn();
					UIManager.inst.PartyInven.gameObject.SetActive(value: true);
					FieldSystem.instance.MainUICanvas.gameObject.SetActive(value: true);
					UIManager.inst.StartCoroutine(ActiveSlotUpdateCo());
				}
				else
				{
					FieldSystem.PartyAdd(Chars[Selected[l].CharacterNum]);
				}
			}
		}
		if (SelectNum >= 2)
		{
			PlayData.TSavedata.LastPickChar1 = PlayData.TSavedata.Party[0].KeyData;
			if (PlayData.TSavedata.SpRule == null || PlayData.TSavedata.SpRule.PSetting.MaxParty != 1)
			{
				PlayData.TSavedata.LastPickChar2 = PlayData.TSavedata.Party[1].KeyData;
			}
			if (PlayData.TSavedata.SpRule != null)
			{
				PlayData.TSavedata.SpRule.GameSetting();
				PlayData.TSavedata.CantStoryAndAchievethisrun = true;
				GDESpecialRuleData gDESpecialRuleData = new GDESpecialRuleData(PlayData.SpalcialRule);
				PlayData.TSavedata.SpRule.Name = "<size=28><b>" + gDESpecialRuleData.Name + "</b></size>";
				PlayData.TSavedata.SpRule.Desc = gDESpecialRuleData.Desc;
				PartyInventory.Ins.SpruleTooltip.TooltipString = PlayData.TSavedata.SpRule.Name + "\n" + PlayData.TSavedata.SpRule.Desc;
				PlayData.TSavedata.SpRule.Key = PlayData.SpalcialRule;
			}
		}
		if (!QuickRestart)
		{
			SelfDestroy();
		}
	}

	public void SpecialApply()
	{
		MasterAudio.PlaySound("SE_ClickButton");
		PickSetting pickSetting = new PickSetting();
		if (PlayData.TSavedata.SpRule != null)
		{
			pickSetting = PlayData.TSavedata.SpRule.PickSetting();
			PlayData.TSavedata.SpRule.PSetting = pickSetting;
			foreach (string item in pickSetting.BanCharacter)
			{
				PlayData.TSavedata.DonAliveChars.Add(item);
			}
			PlayData.TSavedata.SpRule.GameSetting();
			PlayData.TSavedata.CantStoryAndAchievethisrun = true;
			GDESpecialRuleData gDESpecialRuleData = new GDESpecialRuleData(PlayData.SpalcialRule);
			PlayData.TSavedata.SpRule.Name = "<size=28><b>" + gDESpecialRuleData.Name + "</b></size>";
			PlayData.TSavedata.SpRule.Desc = gDESpecialRuleData.Desc;
			PartyInventory.Ins.SpruleTooltip.TooltipString = PlayData.TSavedata.SpRule.Name + "\n" + PlayData.TSavedata.SpRule.Desc;
			PlayData.TSavedata.SpRule.Key = PlayData.SpalcialRule;
		}
		PlayData.TSavedata.Party.Clear();
		PlayData.TSavedata.LucyInfo = new Character();
		PlayData.TSavedata.LucyInfo.LucyInit();
		PlayData.TSavedata.DonAliveChars.Clear();
		PlayData.TSavedata.LucySkills.Clear();
		PlayData.TSavedata.LucySkills.Add(SaveManager.NowData._lucyBasicSkillKey);
		PlayData.TSavedata.LucySkillList_Legendary.Add(SaveManager.NowData._lucyBasicSkillKey);
		PlayData.TSavedata.IdentifyItems.Add(GDEItemKeys.Item_Scroll_Scroll_Identify);
		if (SaveManager.Difficalty != 2)
		{
			PlayData.TSavedata.IdentifyItems.Add(GDEItemKeys.Item_Scroll_Scroll_Uncurse);
			PlayData.TSavedata.IdentifyItems.Add(GDEItemKeys.Item_Scroll_Scroll_Midas);
			PlayData.TSavedata.PassiveList.Add(GDEItemKeys.Item_Passive_CursedMask);
		}
		SelfDestroy();
	}

	private IEnumerator ActiveSlotUpdateCo()
	{
		PartyInventory.Ins.ActiveInven.Align.transform.GetChild(0).GetComponent<Image>().enabled = false;
		yield return new WaitForSeconds(0.01f);
		PartyInventory.Ins.ActiveInven.Align.transform.GetChild(0).GetComponent<Image>().enabled = true;
	}

	public void Output()
	{
		int num = -1;
		SelectedAlly[] selected = Selected;
		for (int i = 0; i < selected.Length; i++)
		{
			if (selected[i].gameObject.activeSelf)
			{
				num++;
			}
		}
		for (int num2 = num; num2 >= 0; num2--)
		{
			if (Selected[num2].CharacterNum != -1)
			{
				Selected[num2].OutPut();
				break;
			}
		}
		foreach (CharacterButton cB in CBList)
		{
			cB.OnPointerExit(null);
		}
	}

	public void Input()
	{
		for (int i = 0; i < Selected.Length; i++)
		{
			if (Selected[i].CharacterNum == NowSelectedVIew)
			{
				return;
			}
		}
		Select();
	}

	public void CancelBtnOver()
	{
		int num = -1;
		SelectedAlly[] selected = Selected;
		for (int i = 0; i < selected.Length; i++)
		{
			if (selected[i].gameObject.activeSelf)
			{
				num++;
			}
		}
		for (int num2 = num; num2 >= 0; num2--)
		{
			if (Selected[num2].CharacterNum != -1)
			{
				Selected[num2].GetComponent<Animator>().Play("Over");
				break;
			}
		}
	}

	public void CancelBtnExit()
	{
		int num = -1;
		SelectedAlly[] selected = Selected;
		for (int i = 0; i < selected.Length; i++)
		{
			if (selected[i].gameObject.activeSelf)
			{
				num++;
			}
		}
		for (int num2 = num; num2 >= 0; num2--)
		{
			if (Selected[num2].CharacterNum != -1)
			{
				Selected[num2].GetComponent<Animator>().Play("Exit");
				break;
			}
		}
	}

	public void InfoView(int Num)
	{
		MasterAudio.PlaySound("SE_ClickButton");
		Name.text = Chars[Num].name;
		if (Chars[Num].Role.Key == GDEItemKeys.CharRole_Role_DPS)
		{
			Role.sprite = RoleB_DPS;
		}
		if (Chars[Num].Role.Key == GDEItemKeys.CharRole_Role_Support)
		{
			Role.sprite = RoleB_Sup;
		}
		if (Chars[Num].Role.Key == GDEItemKeys.CharRole_Role_Tank)
		{
			Role.sprite = RoleB_Tank;
		}
		Desc.text = Chars[Num].SelectInfo;
		PassiveName.text = Chars[Num].PassiveName;
		if (!string.IsNullOrEmpty(Chars[Num].PassiveIcon_Path))
		{
			AddressableLoadManager.LoadAsyncAction(Chars[Num].PassiveIcon_Path, AddressableLoadManager.ManageType.Stage, PassiveImage);
		}
		ChildClear.Clear(Illust);
		ChildClear.Clear(IllustView);
		Misc.UIInstAddressable(Chars[Num].BattleChar_Path, Illust, AddressableLoadManager.ManageType.Stage);
		Misc.UIInstAddressable(Chars[Num].BattleChar_Path, IllustView, AddressableLoadManager.ManageType.Stage);
		InfoAni.Rebind();
		InfoAni.Play("InfoView");
		NowSelectedVIew = Num;
		BattleAlly battleAlly = PlayData.TempBattleChar(Chars[NowSelectedVIew]);
		ppreview.Info = battleAlly.Info;
		Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(Chars[Num].Key);
		if (SaveManager.NowData.GameOptions.CasualMode)
		{
			if (charData.HopeExpertClear >= 1)
			{
				ClearText.gameObject.SetActive(value: true);
				ClearText.text = Misc.InputColor(ScriptLocalization.UI_SelectParty.ClearText_Expert, "556ff6");
			}
			else if (charData.HopeNomalClear >= 1)
			{
				ClearText.gameObject.SetActive(value: true);
				ClearText.text = Misc.InputColor(ScriptLocalization.UI_SelectParty.ClearText_Nomal, "e5a377");
			}
			else
			{
				ClearText.gameObject.SetActive(value: false);
			}
		}
		else if (charData.ExpertClear >= 1)
		{
			ClearText.gameObject.SetActive(value: true);
			ClearText.text = Misc.InputColor(ScriptLocalization.UI_SelectParty.ClearText_Expert, "556ff6");
		}
		else if (charData.NomalClear >= 1)
		{
			ClearText.gameObject.SetActive(value: true);
			ClearText.text = Misc.InputColor(ScriptLocalization.UI_SelectParty.ClearText_Nomal, "e5a377");
		}
		else if (charData.CasualClear >= 1)
		{
			ClearText.gameObject.SetActive(value: true);
			ClearText.text = ScriptLocalization.UI_SelectParty.ClearText_Casual;
		}
		else
		{
			ClearText.gameObject.SetActive(value: false);
		}
	}

	public void Select()
	{
		if (Chars[NowSelectedVIew].Key == GDEItemKeys.Character_TW_Blue || Chars[NowSelectedVIew].Key == GDEItemKeys.Character_TW_Red)
		{
			bool flag = false;
			int num = SelectNum;
			SelectedAlly[] selected = Selected;
			for (int i = 0; i < selected.Length; i++)
			{
				if (selected[i].CharacterNum != -1)
				{
					num--;
				}
				if (num < 2)
				{
					flag = true;
				}
			}
			if (flag)
			{
				if (Chars[NowSelectedVIew].Key == GDEItemKeys.Character_TW_Blue)
				{
					Transform transform = null;
					foreach (CharacterButton cB in CBList)
					{
						if (cB.CharName == GDEItemKeys.Character_TW_Blue)
						{
							transform = cB.GetComponent<CharacterButton>().TextAlign;
							break;
						}
					}
					if (transform == null)
					{
						return;
					}
					BattleText.InstFieldText(transform, ScriptLocalization.System_CharSelect.CantTWBlue);
				}
				if (!(Chars[NowSelectedVIew].Key == GDEItemKeys.Character_TW_Red))
				{
					return;
				}
				Transform transform2 = null;
				foreach (CharacterButton cB2 in CBList)
				{
					if (cB2.CharName == GDEItemKeys.Character_TW_Red)
					{
						transform2 = cB2.GetComponent<CharacterButton>().TextAlign;
						break;
					}
				}
				if (!(transform2 == null))
				{
					BattleText.InstFieldText(transform2, ScriptLocalization.System_CharSelect.CantTWRed);
				}
				return;
			}
			MasterAudio.PlaySound("SE_ClickButton");
			for (int j = 0; j < Chars.Count; j++)
			{
				if (!(Chars[j].Key == GDEItemKeys.Character_TW_Red))
				{
					continue;
				}
				selected = Selected;
				foreach (SelectedAlly selectedAlly in selected)
				{
					if (selectedAlly.CharacterNum == -1)
					{
						selectedAlly.Input(j);
						break;
					}
				}
			}
			for (int k = 0; k < Chars.Count; k++)
			{
				if (!(Chars[k].Key == GDEItemKeys.Character_TW_Blue))
				{
					continue;
				}
				selected = Selected;
				foreach (SelectedAlly selectedAlly2 in selected)
				{
					if (selectedAlly2.CharacterNum == -1)
					{
						selectedAlly2.Input(k);
						break;
					}
				}
			}
			CBListGrayOn();
			return;
		}
		if (SaveManager.NowData.storydata.MainStoryProgress == 7 && string.IsNullOrEmpty(PlayData.SpalcialRule))
		{
			if (NowSelectedVIew == 5)
			{
				BattleText.InstFieldText(CBList[5].GetComponent<CharacterButton>().TextAlign, ScriptLocalization.System_CharSelect.CantAzar);
				return;
			}
			if (NowSelectedVIew == 7)
			{
				BattleText.InstFieldText(CBList[7].GetComponent<CharacterButton>().TextAlign, ScriptLocalization.System_CharSelect.CantPhoenix);
				return;
			}
		}
		if (SaveManager.NowData.storydata.GetStory8orBook && string.IsNullOrEmpty(PlayData.SpalcialRule) && NowSelectedVIew == 5)
		{
			return;
		}
		MasterAudio.PlaySound("SE_ClickButton");
		for (int l = Locked; l < Selected.Length; l++)
		{
			if (Selected[l].CharacterNum == -1)
			{
				Selected[l].Input(NowSelectedVIew);
				break;
			}
		}
		CBListGrayOn();
	}

	public void CBListGrayOn()
	{
		bool flag = false;
		for (int i = 0; i < Selected.Length; i++)
		{
			if (Selected[i].CharacterNum == -1)
			{
				flag = true;
			}
		}
		for (int j = 0; j < CBList.Count; j++)
		{
			if (CBList[j].FaceTrans.GetChild(0).GetComponent<_2dxFX_GrayScale>() != null)
			{
				flag = true;
			}
		}
		if (flag)
		{
			return;
		}
		for (int k = 0; k < CBList.Count; k++)
		{
			if (k != Selected[0].CharacterNum && k != Selected[1].CharacterNum)
			{
				_2dxFX_GrayScale component = CBList[k].Role.GetComponent<_2dxFX_GrayScale>();
				component.enabled = true;
				CBList[k].ClearBG.GetComponent<_2dxFX_GrayScale>().enabled = true;
				CBList[k].FaceTrans.GetChild(0).gameObject.AddComponent<_2dxFX_GrayScale>();
				CBList[k].FaceTrans.GetChild(0).gameObject.GetComponent<_2dxFX_GrayScale>()._EffectAmount = component._EffectAmount;
				CBList[k].FaceTrans.GetChild(0).gameObject.GetComponent<_2dxFX_GrayScale>()._Alpha = component._Alpha;
			}
		}
	}

	public void CBListGrayOff()
	{
		for (int i = 0; i < CBList.Count; i++)
		{
			CBList[i].Role.GetComponent<_2dxFX_GrayScale>().enabled = false;
			CBList[i].ClearBG.GetComponent<_2dxFX_GrayScale>().enabled = false;
			UnityEngine.Object.Destroy(CBList[i].FaceTrans.GetChild(0).gameObject.GetComponent<_2dxFX_GrayScale>());
			CBList[i].FaceTrans.GetChild(0).GetComponent<Image>().material = null;
		}
	}

	public void SkillView()
	{
		MasterAudio.PlaySound("SE_ClickButton");
		GameObject obj = UIManager.InstantiateActive(CollectionPrefab);
		obj.GetComponent<Collections>().IsOnce = true;
		obj.GetComponent<Collections>().cc.CharacterInfoOnName(NowSelectedName);
	}

	public void ModeChange()
	{
		SelfDestroy();
		UIManager.InstantiateActiveAddressable(UIManager.inst.AR_ModeSelectUI, AddressableLoadManager.ManageType.EachStage);
	}

	public void EndMouseOver()
	{
		Apll.GetComponent<_2dxFX_Shiny_Reflect>().enabled = true;
		Apll.GetComponent<Image>().enabled = true;
	}

	public void EndMouseExit()
	{
		Apll.GetComponent<_2dxFX_Shiny_Reflect>().enabled = false;
		Apll.GetComponent<Image>().enabled = false;
	}

	public void SkillViewBtnOver()
	{
		SkillViewLineEffect.gameObject.SetActive(value: true);
		SkillViewEffect.gameObject.SetActive(value: true);
		SkillViewEffect.color = new Color(1f, 1f, 1f, 0.5f);
	}

	public void SkillViewBtnExit()
	{
		SkillViewLineEffect.gameObject.SetActive(value: false);
		SkillViewEffect.gameObject.SetActive(value: false);
	}

	public void SkillViewBtnDown()
	{
		SkillViewEffect.color = new Color(1f, 1f, 1f, 1f);
	}

	public void SkillViewBtnUp()
	{
		SkillViewEffect.color = new Color(1f, 1f, 1f, 0.5f);
	}

	public void Rule_MouseOver()
	{
		Rule_BG.sprite = Rule_Over;
		Rule_Arrow.DOAnchorPosX(10f, 0.5f).SetRelative(isRelative: true);
		Rule_ArrowNormal.DOFade(0f, 0.5f);
		Rule_ArrowOver.DOFade(1f, 0.5f);
	}

	public void Rule_MouseExit()
	{
		Rule_BG.sprite = Rule_Normal;
		Rule_Arrow.DOAnchorPosX(-10f, 0.5f).SetRelative(isRelative: true);
		Rule_ArrowNormal.DOFade(1f, 0.5f);
		Rule_ArrowOver.DOFade(0f, 0.5f);
	}

	public void Rule_MouseClick()
	{
		SelfDestroy();
		UIManager.InstantiateActiveAddressable(UIManager.inst.AR_ChallengeUI, AddressableLoadManager.ManageType.Stage);
	}

	public void SelectLeftBtn(int n)
	{
		foreach (CharacterButton cB in CBList)
		{
			cB.BG.GetComponent<Image>().sprite = cB.NormalBG;
			cB.MainFrame.sprite = cB.OriginFrame;
			cB.MainFrame.SetNativeSize();
			if (cB.ClearBG.sprite != null)
			{
				cB.ClearBG.enabled = true;
			}
		}
		NowShowNum = n;
		CBList[n].BG.GetComponent<Image>().sprite = CBList[n].MouseLeftBG;
		CBList[n].MainFrame.sprite = CBList[n].MouseLeftLine;
		CBList[n].MainFrame.SetNativeSize();
		if (CBList[n].ClearBG.sprite != null)
		{
			CBList[n].ClearBG.enabled = false;
		}
	}

	public void SelectRightBtn(int n)
	{
		bool flag = false;
		bool flag2 = false;
		if (Selected[0].CharacterNum != -1)
		{
			flag = true;
		}
		if ((PlayData.TSavedata.SpRule == null || PlayData.TSavedata.SpRule.PSetting.MaxParty != 1) && Selected[1].CharacterNum != -1)
		{
			flag2 = true;
		}
		if (flag && flag2)
		{
			return;
		}
		foreach (CharacterButton cB in CBList)
		{
			cB.BG.GetComponent<Image>().sprite = cB.NormalBG;
			cB.FG.SetActive(value: false);
			cB.MainFrame.sprite = cB.OriginFrame;
			cB.MainFrame.SetNativeSize();
		}
		NowShowNum = n;
		CBList[n].BG.GetComponent<Image>().sprite = null;
		CBList[n].BG.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
		CBList[n].FG.SetActive(value: true);
		CBList[n].MainFrame.sprite = CBList[n].MouseRightLine;
		CBList[n].MainFrame.SetNativeSize();
		CBList[n].GetComponent<Animator>().Rebind();
		CBList[n].GetComponent<Animator>().Play("CharRightClickAni");
	}
}
