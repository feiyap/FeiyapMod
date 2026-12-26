using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CharStatV3 : UI
{
	public TextMeshProUGUI PartyStatsNum;

	public TextMeshProUGUI PartyManaNum;

	public TextMeshProUGUI PartyDrawNum;

	public TextMeshProUGUI PartySpeedNum;

	public TextMeshProUGUI ManaIncreaseText;

	public TextMeshProUGUI DrawSkillAddText;

	public GameObject[] PartyAlign;

	public GameObject CharacterInfoPre;

	public GameObject SkillView;

	public Animator Ani;

	public SmoothMove LayoutMove;

	public int LayoutNum;

	public bool PartyOpen;

	public TextMeshProUGUI[] SoulNum;

	public Button[] UpgradeButtons;

	public List<CharacterWindow> CWindows;

	[HideInInspector]
	public GameObject SoulStoneObjectWIndow;

	public GameObject SelectButton;

	public GameObject UnlockObject;

	public GameObject ArkItemViewObject;

	public Transform ArkArtAlign;

	public Transform LucySkillAlign;

	private bool IsInited;

	public SimpleTooltip MPTooltip;

	public int NowSelectSkillAlign = -1;

	public GameObject ManaAlign;

	public Sprite Mana;

	public Sprite PlusMana;

	private bool IsOver;

	public override void Start()
	{
		InitCWindows();
	}

	public void InitCWindows()
	{
		if (!IsInited)
		{
			for (int i = 0; i < 4; i++)
			{
				CWindows[i] = Object.Instantiate(CharacterInfoPre, PartyAlign[i].transform).GetComponent<CharacterWindow>();
			}
			IsInited = true;
		}
	}

	public override void Delete()
	{
		Close();
	}

	public override void SelfDestroy()
	{
		UIManager.CharstatClose();
	}

	private void Update()
	{
		float num = PlayData.AP;
		float num2 = PlayData.PartySpeed;
		float num3 = PlayData.GetDraw;
		PartyStatsNum.text = num + "\n" + num2 + "\n" + num3;
		PartyManaNum.text = num.ToString();
		PartyDrawNum.text = num3.ToString();
		PartySpeedNum.text = num2.ToString();
		LayoutMove.Move(new Vector3(0f, 275 * LayoutNum));
		if (PartyOpen)
		{
			foreach (CharacterWindow cWindow in CWindows)
			{
				if (cWindow.gameObject.activeInHierarchy)
				{
					cWindow.Ani.SetBool("Open", value: true);
					cWindow.Ani.SetBool("Alpha", value: false);
				}
				cWindow.Mybutton.enabled = false;
			}
			try
			{
				if (CWindows[LayoutNum].gameObject.activeInHierarchy)
				{
					CWindows[LayoutNum].Ani.SetBool("Alpha", value: true);
				}
			}
			catch
			{
			}
		}
		else
		{
			foreach (CharacterWindow cWindow2 in CWindows)
			{
				if (cWindow2.gameObject.activeInHierarchy)
				{
					cWindow2.Ani.SetBool("Open", value: false);
					cWindow2.Ani.SetBool("Alpha", value: true);
				}
				cWindow2.Mybutton.enabled = true;
			}
		}
		SoulNum[0].text = PlayData.MPUpgradeNum[PlayData.TSavedata.SoulUpgrade.AP].ToString();
		SoulNum[1].text = PlayData.DrawUpgradeNum[PlayData.TSavedata.SoulUpgrade.SkillDraw].ToString();
		MPTooltip.enabled = false;
		if (PlayData.MPUpgradeNum[PlayData.TSavedata.SoulUpgrade.AP] <= PlayData.Soul && BattleSystem.instance == null)
		{
			if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.RuleChange.PartyManaUnlock)
			{
				UpgradeButtons[0].interactable = true;
			}
			else if (PlayData.TSavedata.SoulUpgrade.AP == 1)
			{
				int num4 = 0;
				foreach (Character item in PlayData.TSavedata.Party)
				{
					if (item.LV != 1)
					{
						num4++;
					}
				}
				if (num4 <= 2)
				{
					UpgradeButtons[0].interactable = false;
					MPTooltip.enabled = true;
					MPTooltip.TooltipString = ScriptLocalization.UI.MPUpLv_1;
				}
				else
				{
					UpgradeButtons[0].interactable = true;
				}
			}
			else if (PlayData.TSavedata.SoulUpgrade.AP == 2)
			{
				if (PlayData.TSavedata.Party.Count <= 3 || PlayData.TSavedata.Party.Find((Character a) => a.LV <= 2) != null)
				{
					UpgradeButtons[0].interactable = false;
					MPTooltip.enabled = true;
					MPTooltip.TooltipString = ScriptLocalization.UI.MPUpLv_2;
				}
				else
				{
					UpgradeButtons[0].interactable = true;
				}
			}
			else
			{
				UpgradeButtons[0].interactable = true;
			}
		}
		else
		{
			UpgradeButtons[0].interactable = false;
		}
		if (PlayData.DrawUpgradeNum[PlayData.TSavedata.SoulUpgrade.SkillDraw] <= PlayData.Soul && BattleSystem.instance == null)
		{
			UpgradeButtons[1].interactable = true;
		}
		else
		{
			UpgradeButtons[1].interactable = false;
		}
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKeyDown(KeyCode.Tab) && UIManager.NowActiveUI == this && !Misc.NullCheck(UIManager.NowActiveUI) && !UIManager.NowActiveUI.DisableBack)
			{
				UIManager.BackButton();
			}
		}
		else if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[8]) && UIManager.NowActiveUI == this && !Misc.NullCheck(UIManager.NowActiveUI) && !UIManager.NowActiveUI.DisableBack)
		{
			UIManager.BackButton();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_VIEW_KEY) && UIManager.NowActiveUI == this && !Misc.NullCheck(UIManager.NowActiveUI) && !UIManager.NowActiveUI.DisableBack)
		{
			UIManager.BackButton();
		}
		if (UpgradeButtons[0].interactable)
		{
			ManaIncreaseText.color = Color.white;
		}
		else
		{
			ManaIncreaseText.color = Color.gray;
		}
		if (UpgradeButtons[1].interactable)
		{
			DrawSkillAddText.color = Color.white;
		}
		else
		{
			DrawSkillAddText.color = Color.gray;
		}
		if (IsOver)
		{
			return;
		}
		for (int num5 = 0; num5 < ManaAlign.transform.childCount; num5++)
		{
			if (num5 < PlayData.AP)
			{
				ManaAlign.transform.GetChild(num5).gameObject.SetActive(value: true);
			}
			else
			{
				ManaAlign.transform.GetChild(num5).gameObject.SetActive(value: false);
			}
		}
		if (PlayData.AP > 5)
		{
			ManaAlign.GetComponent<GridLayoutGroup>().padding.top = 7;
		}
	}

	public void MPUpgrade()
	{
		if (PlayData.TSavedata.SoulUpgrade.AP >= 6)
		{
			return;
		}
		PlayData.Soul -= PlayData.MPUpgradeNum[PlayData.TSavedata.SoulUpgrade.AP];
		PlayData.TSavedata.SoulUpgrade.AP++;
		MasterAudio.PlaySound("SE_MpRe");
		for (int i = 0; i < ManaAlign.transform.childCount; i++)
		{
			ManaAlign.transform.GetChild(i).GetComponent<Image>().sprite = Mana;
		}
		for (int j = 0; j < PlayData.AP; j++)
		{
			ManaAlign.transform.GetChild(j).gameObject.SetActive(value: true);
		}
		List<IP_ManaUp> list = new List<IP_ManaUp>();
		if (PlayData.TSavedata.SpRule != null)
		{
			list.Add(PlayData.TSavedata.SpRule as IP_ManaUp);
		}
		foreach (IP_ManaUp item in list)
		{
			item?.ManaUp();
		}
	}

	public void SPDUpgrade()
	{
		PlayData.Soul -= PlayData.SPDUpgradeNum[PlayData.TSavedata.SoulUpgrade.SPD];
		PlayData.TSavedata.SoulUpgrade.SPD++;
	}

	public void ESCButton()
	{
		if (UIManager.NowActiveUI != this && UIManager.BeforeUI.Count == 0 && UIManager.WaitUi.Count == 0)
		{
			SelfDestroy();
		}
		if (UIManager.NowActiveUI == this && !Misc.NullCheck(UIManager.NowActiveUI) && !UIManager.NowActiveUI.DisableBack)
		{
			UIManager.BackButton();
		}
	}

	public void DrawUpgrade()
	{
		PlayData.Soul -= PlayData.DrawUpgradeNum[PlayData.TSavedata.SoulUpgrade.SkillDraw];
		PlayData.TSavedata.SoulUpgrade.SkillDraw++;
		List<Skill> skills = ReturnLucyDrawCard();
		SkillButton.SkillClickDel skillClickDel = SkillAdd;
		SelectSkillList.NewSelectSkillList(back: false, ScriptLocalization.System_Item.SkillAdd, skills, skillClickDel);
	}

	public static List<Skill> ReturnLucyDrawCard(int returnNum = 3)
	{
		List<Skill> list = new List<Skill>();
		List<GDESkillData> Myskills = new List<GDESkillData>();
		foreach (GDESkillData i in PlayData.ALLSKILLLIST)
		{
			if (i.User == "LucyDraw3" && PlayData.TSavedata.SoulUpgrade.SkillDraw >= 1 && SaveManager.IsUnlock(i))
			{
				Myskills.Add(i);
			}
			else if (i.User == "LucyDraw" && SaveManager.IsUnlock(i) && (i.LucyPartyDraw == "" || PlayData.TSavedata.Party.Find((Character a) => a.KeyData == i.LucyPartyDraw) != null))
			{
				Myskills.Add(i);
			}
		}
		int i2;
		for (i2 = 0; i2 < Myskills.Count; i2++)
		{
			if (Myskills[i2].LucyPartyDraw != "" && PlayData.TSavedata.LucySkills.Find((string a) => a == Myskills[i2].KeyID) != null)
			{
				Myskills.RemoveAt(i2);
				i2--;
			}
		}
		for (int num = 0; num < returnNum; num++)
		{
			GDESkillData gDESkillData = Myskills.Random(RandomClassKey.LucyDraw);
			Myskills.Remove(gDESkillData);
			if (!SaveManager.IsUnlock(gDESkillData.Key, SaveManager.NowData.unlockList.SkillPreView))
			{
				SaveManager.NowData.unlockList.SkillPreView.Add(gDESkillData.Key);
			}
			list.Add(Skill.TempSkill(gDESkillData.Key, PlayData.TempBattleTeam.DummyChar, PlayData.TempBattleTeam).CloneSkill());
		}
		return list;
	}

	public void SkillAdd(SkillButton Mybutton)
	{
		PlayData.TSavedata.LucySkills.Add(Mybutton.Myskill.MySkill.KeyID);
		ChildClear.Clear(LucySkillAlign);
		foreach (string lucySkill in PlayData.TSavedata.LucySkills)
		{
			GameObject obj = Object.Instantiate(SkillView);
			obj.transform.SetParent(LucySkillAlign);
			Misc.UIInit(obj);
			obj.GetComponent<SkillButtonMain>().Skillbutton.InputData(Skill.TempSkill(lucySkill, PlayData.BattleDummy, PlayData.TempBattleTeam));
		}
	}

	public void SlotUpgrade()
	{
		PlayData.Soul -= PlayData.SlotUpgradeNum[PlayData.TSavedata.SoulUpgrade.SkillSlot];
		PlayData.TSavedata.SoulUpgrade.SkillSlot++;
	}

	public void Close()
	{
		foreach (CharacterWindow cWindow in CWindows)
		{
			if (cWindow.gameObject.activeInHierarchy && cWindow.isOpended)
			{
				cWindow.Close();
				return;
			}
		}
		Ani.Play("CharStat_Off");
		ToolTipWindow.ToolTipDestroy();
	}

	public void Init()
	{
		InitCWindows();
		if (SaveManager.NowData.TutorialFlags[10])
		{
			TutorialSystem.TutorialFlag(11);
		}
		Ani.Play("CharStat_On");
		PartyOpen = false;
		LayoutNum = 0;
		foreach (CharacterWindow cWindow in CWindows)
		{
			cWindow.gameObject.SetActive(value: false);
		}
		for (int i = 0; i < PlayData.Battleallys.Count; i++)
		{
			CWindows[i].gameObject.SetActive(value: true);
			CWindows[i].Init(PlayData.Battleallys[i], this, i);
			CWindows[i].isOpended = false;
			if (CWindows[i].gameObject.activeInHierarchy)
			{
				CWindows[i].Ani.Play("CharInfo_Open_Close", 0, 1f);
			}
		}
		ChildClear.Clear(ArkArtAlign);
		foreach (Item_Passive item in PlayData.Passive)
		{
			if (item != null)
			{
				Object.Instantiate(ArkItemViewObject, ArkArtAlign).GetComponent<ArkItemView>().Init(item);
			}
		}
		ChildClear.Clear(LucySkillAlign);
		foreach (string lucySkill in PlayData.TSavedata.LucySkills)
		{
			GameObject obj = Object.Instantiate(SkillView);
			obj.transform.SetParent(LucySkillAlign);
			Misc.UIInit(obj);
			obj.GetComponent<SkillButtonMain>().Skillbutton.InputData(Skill.TempSkill(lucySkill, PlayData.BattleDummy, PlayData.TempBattleTeam));
		}
	}

	public void SkillUPdate()
	{
		for (int i = 0; i < PlayData.Battleallys.Count; i++)
		{
			CWindows[i].gameObject.SetActive(value: true);
			CWindows[i].Init(PlayData.Battleallys[i], this, i);
			CWindows[i].isOpended = false;
			if (CWindows[i].gameObject.activeInHierarchy)
			{
				CWindows[i].Ani.Play("CharInfo_Open_Close", 0, 1f);
			}
			CWindows[i].ParamSkillNum.SetParameterValue("SkillNum", PlayData.Battleallys[i].Skills.Count.ToString());
		}
		ChildClear.Clear(LucySkillAlign);
		foreach (string lucySkill in PlayData.TSavedata.LucySkills)
		{
			GameObject obj = Object.Instantiate(SkillView);
			obj.transform.SetParent(LucySkillAlign);
			Misc.UIInit(obj);
			obj.GetComponent<SkillButtonMain>().Skillbutton.InputData(Skill.TempSkill(lucySkill, PlayData.BattleDummy, PlayData.TempBattleTeam));
		}
	}

	public override void OnDrop(PointerEventData eventData)
	{
	}

	public void Skill_NameAlign()
	{
		foreach (CharacterWindow cWindow in CWindows)
		{
			NowSelectSkillAlign = -1;
			cWindow.SkillAlignChange(0);
		}
	}

	public void SkillAlignChange(int n)
	{
		foreach (CharacterWindow cWindow in CWindows)
		{
			NowSelectSkillAlign = -1;
			if (n == 0)
			{
				cWindow.SkillAlignCheck(0);
			}
		}
	}

	public void ManaAlignShow()
	{
		IsOver = true;
		ManaAlign.transform.GetChild(PlayData.AP).GetComponent<Image>().sprite = PlusMana;
		ManaAlign.transform.GetChild(PlayData.AP).gameObject.SetActive(value: true);
		if (PlayData.AP + 1 > 5)
		{
			ManaAlign.GetComponent<GridLayoutGroup>().padding.top = 7;
		}
		SoulNum[0].color = Color.white;
	}

	public void ManaAlignHide()
	{
		IsOver = false;
		for (int i = PlayData.AP; i < ManaAlign.transform.childCount; i++)
		{
			ManaAlign.transform.GetChild(i).gameObject.SetActive(value: false);
			ManaAlign.transform.GetChild(i).GetComponent<Image>().sprite = Mana;
		}
		if (PlayData.AP <= 5)
		{
			ManaAlign.GetComponent<GridLayoutGroup>().padding.top = 15;
		}
		SoulNum[0].color = new Color(0.93f, 0.79f, 1f);
	}

	public void DrawUpgradeEnter()
	{
		SoulNum[1].color = Color.white;
	}

	public void DrawUpgradeExit()
	{
		SoulNum[1].color = new Color(0.93f, 0.79f, 1f);
	}

	public void PointerBoolSet(bool b)
	{
		foreach (CharacterWindow cWindow in CWindows)
		{
			cWindow.IsEnter = b;
		}
	}

	public void ShowMySkill()
	{
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < LucySkillAlign.childCount; i++)
		{
			list.Add(LucySkillAlign.GetChild(i).GetComponent<SkillButtonMain>().Skillbutton.Myskill);
		}
		for (int j = 0; j < CWindows.Count; j++)
		{
			for (int k = 0; k < CWindows[j].SkillAlign.transform.childCount; k++)
			{
				if (CWindows[j].gameObject.activeSelf)
				{
					list.Add(CWindows[j].SkillAlign.transform.GetChild(k).GetComponent<SkillButtonMain>().Skillbutton.Myskill);
				}
			}
		}
		SelectSkillList selectSkillList = SelectSkillList.NewSelectSkillList(back: true, ScriptLocalization.System_SkillSelect.ShowMySkill, list, null);
		selectSkillList.gameObject.SetActive(value: true);
		selectSkillList.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
	}
}
