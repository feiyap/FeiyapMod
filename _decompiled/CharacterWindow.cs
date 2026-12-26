using System;
using System.Collections.Generic;
using System.Text;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CharacterWindow : MonoBehaviour, IDropHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	public GameObject SkillView;

	public GameObject Illust;

	public GameObject SkillAlign;

	public GameObject EquipAlign;

	public TextMeshProUGUI StatText;

	public TextMeshProUGUI ResistText;

	public TextMeshProUGUI SuccessText;

	public TextMeshProUGUI HP;

	public TextMeshProUGUI LV;

	public TextMeshProUGUI Name;

	public TextMeshProUGUI PassiveName;

	public Image PassiveImage;

	public Image HPBar;

	public TextMeshProUGUI SoulStoneNum;

	public Button Mybutton;

	public Animator Ani;

	public BattleAlly AllyCharacter;

	public bool isOpended;

	public CharStatV3 CharStat;

	public int MyNum;

	public bool LevelupOn;

	public Button Levelupbutton;

	public BasicSkill BasicSkillView;

	public Image BackShadow;

	public LocalizationParamsManager ParamSkillNum;

	public LocalizationParamsManager ParamPassiveName;

	public GameObject Highlight;

	public TextMeshProUGUI LevelUpText;

	public List<Image> SkillAlignList;

	public Sprite AlignCheckImage;

	public Sprite AlignNonCheckImage;

	public GameObject SkillAlignSelect;

	public Image RoleImage;

	public Sprite Role_ATK;

	public Sprite Role_DEF;

	public Sprite Role_SUP;

	public Image LevelUpImage;

	public Sprite Level_Normal;

	public Sprite Level_Over;

	public Button BasicSkillSetBtn;

	public Button ForgetBtn;

	public Sprite BackShadowNormal;

	public Sprite BackShadowOver;

	public bool IsEnter;

	private void Start()
	{
		if (AllyCharacter != null)
		{
			ParamPassiveName.SetParameterValue("PassiveName", AllyCharacter.Info.PassiveName);
			ParamSkillNum.SetParameterValue("SkillNum", AllyCharacter.Skills.Count.ToString());
		}
	}

	public string StatValue(float Stat, float LevelUPStat, bool Per = true)
	{
		string text = "";
		if (LevelUPStat == 0f)
		{
			text = Math.Round(Stat, 1).ToString();
			if (Per)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(text);
				stringBuilder.Append("%");
				return stringBuilder.ToString();
			}
		}
		else
		{
			if (Per)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append(Math.Round(Stat + LevelUPStat, 1).ToString());
				stringBuilder2.Append("%");
				return Misc.InputColor(stringBuilder2.ToString(), "BEBCFFFF");
			}
			text = Misc.InputColor(Math.Round(Stat + LevelUPStat, 1).ToString(), "BEBCFFFF");
		}
		return text;
	}

	private void Update()
	{
		if (BattleSystem.instance == null && CharStat.SoulStoneObjectWIndow == null && AllyCharacter.Info.UpgradeStoneNum <= PlayData.Soul && AllyCharacter.Info.LV < Character.MAXLV)
		{
			Levelupbutton.interactable = true;
		}
		else
		{
			Levelupbutton.interactable = false;
		}
		int skillMinNum = PlayData.TSavedata.SkillMinNum;
		if (BattleSystem.instance == null && SkillAlign.transform.childCount > skillMinNum)
		{
			ForgetBtn.interactable = true;
		}
		else
		{
			ForgetBtn.interactable = false;
		}
		if (BattleSystem.instance == null && Misc.NullCheck(AllyCharacter.Info.GetData.FixedBasicSkill))
		{
			BasicSkillSetBtn.interactable = true;
		}
		else
		{
			BasicSkillSetBtn.interactable = false;
		}
		if (ForgetBtn.interactable)
		{
			ForgetBtn.GetComponent<SimpleTooltip>().enabled = false;
		}
		else
		{
			ForgetBtn.GetComponent<SimpleTooltip>().enabled = true;
			ForgetBtn.GetComponent<SimpleTooltip>().TooltipString = string.Format(ScriptLocalization.UI_CharInfo.CantSkillChange, skillMinNum + 1);
		}
		HP.text = AllyCharacter.Info.Hp + "/" + AllyCharacter.GetStat.maxhp;
		Stat stat = new Stat();
		if (LevelupOn)
		{
			Stat stat2 = AllyCharacter.Info.AllyLevelPlusStat();
			stat = AllyCharacter.Info.AllyLevelPlusStat(1);
			stat -= stat2;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(AllyCharacter.Info.Hp);
			stringBuilder.Append("/");
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append(stringBuilder.ToString());
			stringBuilder2.Append(Misc.InputColor((AllyCharacter.GetStat.maxhp + stat.maxhp).ToString(), "BEBCFFFF"));
			HP.text = stringBuilder2.ToString();
		}
		PassiveName.text = AllyCharacter.Info.PassiveName;
		StringBuilder stringBuilder3 = new StringBuilder();
		stringBuilder3.Append(StatValue(AllyCharacter.GetStat.atk, stat.atk, Per: false));
		stringBuilder3.Append("\n");
		stringBuilder3.Append(StatValue(AllyCharacter.GetStat.reg, stat.reg, Per: false));
		stringBuilder3.Append("\n");
		stringBuilder3.Append(StatValue(AllyCharacter.GetStat.def, stat.def));
		stringBuilder3.Append("\n");
		stringBuilder3.Append(StatValue(AllyCharacter.GetStat.hit, stat.hit));
		stringBuilder3.Append("\n");
		stringBuilder3.Append(StatValue(AllyCharacter.GetStat.dod, stat.dod));
		stringBuilder3.Append("\n");
		stringBuilder3.Append(StatValue(AllyCharacter.GetStat.cri, stat.cri));
		stringBuilder3.Append("\n");
		stringBuilder3.Append(StatValue(AllyCharacter.GetStat.DeadImmune, stat.DeadImmune));
		StatText.text = stringBuilder3.ToString();
		StringBuilder stringBuilder4 = new StringBuilder();
		stringBuilder4.Append(StatValue(AllyCharacter.GetStat.RES_DEBUFF, stat.RES_DEBUFF));
		stringBuilder4.Append("\n");
		stringBuilder4.Append(StatValue(AllyCharacter.GetStat.RES_CC, stat.RES_CC));
		stringBuilder4.Append("\n");
		stringBuilder4.Append(StatValue(AllyCharacter.GetStat.RES_DOT, stat.RES_DOT));
		StringBuilder stringBuilder5 = new StringBuilder();
		stringBuilder5.Append(StatValue(AllyCharacter.GetStat.HIT_DEBUFF, stat.HIT_DEBUFF));
		stringBuilder5.Append("\n");
		stringBuilder5.Append(StatValue(AllyCharacter.GetStat.HIT_CC, stat.HIT_CC));
		stringBuilder5.Append("\n");
		stringBuilder5.Append(StatValue(AllyCharacter.GetStat.HIT_DOT, stat.HIT_DOT));
		ResistText.text = stringBuilder4.ToString();
		SuccessText.text = stringBuilder5.ToString();
		Name.text = AllyCharacter.Info.Name;
		if (AllyCharacter.Info.GetData.Role.Key == GDEItemKeys.CharRole_Role_DPS)
		{
			RoleImage.sprite = Role_ATK;
		}
		if (AllyCharacter.Info.GetData.Role.Key == GDEItemKeys.CharRole_Role_Tank)
		{
			RoleImage.sprite = Role_DEF;
		}
		if (AllyCharacter.Info.GetData.Role.Key == GDEItemKeys.CharRole_Role_Support)
		{
			RoleImage.sprite = Role_SUP;
		}
		if (AllyCharacter.Info.LV >= Character.MAXLV)
		{
			LV.text = "Lv.MAX";
			SoulStoneNum.gameObject.SetActive(value: false);
		}
		else
		{
			LV.text = "Lv " + AllyCharacter.Info.LV;
			SoulStoneNum.text = AllyCharacter.Info.UpgradeStoneNum.ToString();
			SoulStoneNum.gameObject.SetActive(value: true);
		}
		HPBar.fillAmount = Misc.NumToPer(AllyCharacter.GetStat.maxhp, AllyCharacter.Info.Hp) / 100f;
		if (AllyCharacter.Info.LV >= 2 || AllyCharacter.Info.GetData.Key == GDEItemKeys.Character_Phoenix)
		{
			PassiveImage.color = Color.white;
		}
		else
		{
			PassiveImage.color = Color.gray;
		}
		if (isOpended && IsEnter)
		{
			if (Input.GetAxis("Mouse ScrollWheel") > 0f)
			{
				Upbutton();
			}
			else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
			{
				DownButton();
			}
		}
	}

	public void Open()
	{
		Highlight.SetActive(value: false);
		if (!isOpended)
		{
			isOpended = true;
			CharStat.LayoutNum = MyNum;
			ParamSkillNum.SetParameterValue("SkillNum", AllyCharacter.Skills.Count.ToString());
			CharStat.PartyOpen = true;
			Mybutton.enabled = false;
			if (SaveManager.NowData.TutorialFlags[11])
			{
				TutorialSystem.TutorialFlag(18);
			}
		}
	}

	public void Close()
	{
		foreach (CharacterWindow cWindow in CharStat.CWindows)
		{
			cWindow.isOpended = false;
		}
		Mybutton.enabled = true;
		CharStat.LayoutNum = 0;
		CharStat.PartyOpen = false;
	}

	public void Upbutton()
	{
		CharStat.LayoutNum--;
		if (CharStat.LayoutNum < 0)
		{
			CharStat.LayoutNum = PlayData.Battleallys.Count - 1;
		}
	}

	public void DownButton()
	{
		CharStat.LayoutNum++;
		if (CharStat.LayoutNum > PlayData.Battleallys.Count - 1)
		{
			CharStat.LayoutNum = 0;
		}
	}

	public void Init()
	{
		Init(AllyCharacter, CharStat, MyNum);
	}

	public void Init(BattleAlly CInfo, CharStatV3 ch, int num)
	{
		LevelupOn = false;
		MyNum = num;
		GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 0f, 0f);
		CharStat = ch;
		AllyCharacter = CInfo;
		AllyCharacter.Skills = Skill.CharToSkills(AllyCharacter, PlayData.TempBattleTeam);
		CharEquipInven component = GetComponent<CharEquipInven>();
		component.SlotClear();
		component.Info = CInfo.Info;
		component.CreateInven(AllyCharacter.Info.Equip);
		component.Equip = true;
		if (BattleSystem.instance != null)
		{
			component.ItemView = true;
		}
		else
		{
			component.ItemView = false;
		}
		component.ItemUpdateFromInven();
		ChildClear.Clear(Illust.transform);
		GameObject obj = AddressableLoadManager.Instantiate(CInfo.Info.GetData.BattleChar_Path, AddressableLoadManager.ManageType.Stage, Illust.transform);
		obj.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 0f, 0f);
		obj.transform.localScale = new Vector3(1f, 1f, 1f);
		ChildClear.Clear(SkillAlign.transform);
		foreach (Skill skill in AllyCharacter.Skills)
		{
			GameObject obj2 = UnityEngine.Object.Instantiate(SkillView, SkillAlign.transform);
			obj2.GetComponent<SkillButtonMain>().Skillbutton.CharStatView = true;
			obj2.GetComponent<SkillButtonMain>().Skillbutton.InputData(skill);
			obj2.GetComponent<SkillButtonMain>().Skillbutton.ClickDelegate = ToBasicSkill;
		}
		if (!string.IsNullOrEmpty(CInfo.Info.GetData.PassiveIcon_Path))
		{
			AddressableLoadManager.LoadAsyncAction(CInfo.Info.GetData.PassiveIcon_Path, AddressableLoadManager.ManageType.Stage, PassiveImage);
		}
		BasicSkillView.SkillInput(CInfo.Info.BasicSkill, CInfo, PlayData.TempBattleTeam);
	}

	public void ToBasicSkill(SkillButton Mybutton)
	{
		if (!(BattleSystem.instance != null))
		{
			GameObject obj = UIManager.InstantiateActive(CharStat.SelectButton);
			obj.transform.position = Mybutton.transform.position;
			List<ButtonData> list = new List<ButtonData>();
			ButtonData buttonData = new ButtonData
			{
				call = delegate
				{
					BasicSkillSet(Mybutton);
				}
			};
			if (Mybutton.Myskill.MySkill.NoBasicSkill || Mybutton.Myskill.CharinfoSkilldata.SKillExtended != null)
			{
				buttonData.interact = false;
				buttonData.ToolTipstring = ScriptLocalization.Battle_Keyword.NoBasicSkill_Desc;
			}
			buttonData.Text = ScriptLocalization.UI_CharInfo.ToBasic;
			if (Misc.NullCheck(AllyCharacter.Info.GetData.FixedBasicSkill))
			{
				list.Add(buttonData);
			}
			ButtonData buttonData2 = new ButtonData
			{
				Text = ScriptLocalization.UI_CharInfo.ForgetSkill,
				call = delegate
				{
					ForgetSkillSet(Mybutton);
				}
			};
			int skillMinNum = PlayData.TSavedata.SkillMinNum;
			if (Mybutton.CharData.Info.SkillDatas.Count <= skillMinNum)
			{
				buttonData2.interact = false;
				buttonData2.ToolTipstring = string.Format(ScriptLocalization.UI_CharInfo.CantSkillChange, skillMinNum + 1);
			}
			if (Mybutton.Myskill.CharinfoSkilldata.SKillExtended != null)
			{
				buttonData2.interact = false;
				buttonData2.ToolTipstring = ScriptLocalization.UI_CharInfo.CantSkillChange2;
			}
			list.Add(buttonData2);
			list.Add(new ButtonData
			{
				Text = ScriptLocalization.UI.Cancel
			});
			obj.GetComponent<SelectButtons>().Init(list);
		}
	}

	public List<Skill> GetRandomSkill()
	{
		List<Skill> list = new List<Skill>();
		List<GDESkillData> characterSkillNoOverLap = PlayData.GetCharacterSkillNoOverLap(AllyCharacter.Info, Rare: false);
		int num = 3;
		for (int i = 0; i < num; i++)
		{
			if (characterSkillNoOverLap.Count == 0)
			{
				break;
			}
			GDESkillData gDESkillData = characterSkillNoOverLap.RandomSkill(AllyCharacter.Info);
			characterSkillNoOverLap.Remove(gDESkillData);
			list.Add(Skill.TempSkill(gDESkillData.Key, AllyCharacter, PlayData.TempBattleTeam).CloneSkill());
			if (!SaveManager.IsUnlock(gDESkillData.Key, SaveManager.NowData.unlockList.SkillPreView))
			{
				SaveManager.NowData.unlockList.SkillPreView.Add(gDESkillData.Key);
			}
		}
		if (PlayData.Passive.Find((Item_Passive a) => a.itemkey == GDEItemKeys.Item_Passive_505Error) != null)
		{
			List<GDESkillData> list2 = new List<GDESkillData>();
			foreach (GDESkillData item in PlayData.ALLSKILLLIST)
			{
				if (item.User != "" && item.Category.Key != GDEItemKeys.SkillCategory_LucySkill && item.Category.Key != GDEItemKeys.SkillCategory_DefultSkill && item.User != GDEItemKeys.Character_LucyC && !item.NoDrop && !item.Lock && item.User != AllyCharacter.Info.KeyData)
				{
					GDECharacterData gDECharacterData = new GDECharacterData(item.User);
					if (!(item.KeyID == GDEItemKeys.Skill_S_Phoenix_6) && !(item.Key == GDEItemKeys.Skill_S_Phoenix_6) && gDECharacterData != null && Misc.IsUseableCharacter(gDECharacterData.Key))
					{
						list2.Add(item);
					}
				}
			}
			List<GDESkillData> list3 = new List<GDESkillData>();
			List<Skill> list4 = new List<Skill>();
			list3.AddRange(list2.Random(RandomClassKey.AllSkill, 3));
			foreach (GDESkillData item2 in list3)
			{
				list4.Add(Skill.TempSkill(item2.Key, AllyCharacter, AllyCharacter.MyTeam));
			}
			list.AddRange(list4);
		}
		return list;
	}

	public void Upgrade(bool free = false)
	{
		if ((!free && AllyCharacter.Info.UpgradeStoneNum > PlayData.Soul) || !(BattleSystem.instance == null) || !(CharStat.SoulStoneObjectWIndow == null))
		{
			return;
		}
		if (!free)
		{
			PlayData.Soul -= AllyCharacter.Info.UpgradeStoneNum;
		}
		AllyCharacter.Info.InputSoul += AllyCharacter.Info.UpgradeStoneNum;
		new List<Skill>();
		SkillButton.SkillClickDel skillClickDel = SkillAdd;
		LevelUp();
		FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(GetRandomSkill(), skillClickDel, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: true, ShowMySkillBtn: true, ShowFace: false));
		if (SaveManager.Difficalty == 2 && AllyCharacter.Info.LV == 2)
		{
			FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(GetRandomSkill(), skillClickDel, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: true, ShowMySkillBtn: true, ShowFace: false));
		}
		if (AllyCharacter.Info.Passive != null && AllyCharacter.Info.Passive is IP_LevelUp iP_LevelUp)
		{
			iP_LevelUp.LevelUp();
		}
		List<IP_LevelUp> list = new List<IP_LevelUp>();
		foreach (Item_Passive item in PlayData.Passive)
		{
			if (item.ItemScript.OnePassive)
			{
				list.Add(item.ItemScript as IP_LevelUp);
			}
		}
		if (PlayData.TSavedata.SpRule != null)
		{
			list.Add(PlayData.TSavedata.SpRule as IP_LevelUp);
		}
		foreach (IP_LevelUp item2 in list)
		{
			item2?.LevelUp();
		}
	}

	public void LevelUp()
	{
		int maxhp = AllyCharacter.Info.get_stat.maxhp;
		if (AllyCharacter.Info.LV == 1 && !AllyCharacter.Info.GetData.PassiveUnlockLV1)
		{
			PassiveUnlock component = UIManager.InstantiateActive(UIManager.inst.PassiveUnlockUI).GetComponent<PassiveUnlock>();
			component.Init(AllyCharacter.Info);
			component.DisableBack = true;
		}
		AllyCharacter.Info.LV++;
		AllyCharacter.Info.ForceGetStat();
		if (AllyCharacter.Info.get_stat.maxhp > maxhp)
		{
			AllyCharacter.Info.HealHP(AllyCharacter.Info.get_stat.maxhp - maxhp);
		}
	}

	public void SkillAdd(SkillButton Mybutton)
	{
		AllyCharacter.Info.UseSoulStone(Mybutton.Myskill);
		Init();
		ParamSkillNum.SetParameterValue("SkillNum", AllyCharacter.Skills.Count.ToString());
		TutorialSystem.TutorialFlag(12);
		CharStat.SkillAlignChange(CharStat.NowSelectSkillAlign);
	}

	public void LevelUPEnter()
	{
		if (AllyCharacter.Info.LV < Character.MAXLV)
		{
			LevelupOn = true;
		}
		if (Levelupbutton.interactable)
		{
			SoulStoneNum.color = Color.white;
			LevelUpImage.sprite = Level_Over;
		}
	}

	public void LevelUpExit()
	{
		if (AllyCharacter.Info.LV < Character.MAXLV)
		{
			LevelupOn = false;
		}
		if (Levelupbutton.interactable)
		{
			SoulStoneNum.color = new Color(0.93f, 0.79f, 1f);
			LevelUpImage.sprite = Level_Normal;
		}
	}

	public void OnDrop(PointerEventData eventData)
	{
		UI.Drop(base.gameObject);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!CharStat.PartyOpen)
		{
			Highlight.SetActive(value: true);
			BackShadow.sprite = BackShadowOver;
		}
		IsEnter = true;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		Highlight.SetActive(value: false);
		BackShadow.sprite = BackShadowNormal;
	}

	public void PointerBoolSet(bool b)
	{
		if (!(CharStat != null))
		{
			return;
		}
		foreach (CharacterWindow cWindow in CharStat.CWindows)
		{
			cWindow.IsEnter = b;
		}
	}

	public void SkillAlignChange(int n)
	{
		if (CharStat == null || CharStat.NowSelectSkillAlign == n)
		{
			return;
		}
		CharStat.NowSelectSkillAlign = n;
		foreach (Image skillAlign in SkillAlignList)
		{
			skillAlign.sprite = AlignNonCheckImage;
		}
		SkillAlignList[n].sprite = AlignCheckImage;
	}

	public void SkillAlignCheck(int n)
	{
		if (CharStat == null || n != 0)
		{
			return;
		}
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < SkillAlign.transform.childCount; i++)
		{
			list.Add(SkillAlign.transform.GetChild(i).gameObject);
		}
		if (CharStat.NowSelectSkillAlign != 0)
		{
			return;
		}
		list.Sort((GameObject a, GameObject b) => a.GetComponent<SkillButtonMain>().Skillbutton.Name.text.CompareTo(b.GetComponent<SkillButtonMain>().Skillbutton.Name.text));
		GameObject gameObject = new GameObject("TestObj");
		foreach (GameObject item in list)
		{
			item.transform.SetParent(gameObject.transform);
		}
		foreach (GameObject item2 in list)
		{
			item2.transform.SetParent(SkillAlign.transform);
		}
		UnityEngine.Object.Destroy(gameObject);
	}

	public void SkillAlignOver(int n)
	{
		if (CharStat.NowSelectSkillAlign == n)
		{
			return;
		}
		foreach (Image skillAlign in SkillAlignList)
		{
			skillAlign.color = new Color(1f, 1f, 1f, 0.5f);
		}
		SkillAlignList[n].color = new Color(1f, 1f, 1f, 1f);
	}

	public void SkillAlignExit(int n)
	{
		if (CharStat.NowSelectSkillAlign == n)
		{
			return;
		}
		foreach (Image skillAlign in SkillAlignList)
		{
			skillAlign.color = new Color(1f, 1f, 1f, 0.5f);
		}
	}

	public void SkillAlignSelectUI()
	{
		SkillAlignSelect.SetActive(!SkillAlignSelect.activeSelf);
	}

	public void BasicSkillSet(SkillButton Mybutton)
	{
		SkillButton skillButton = null;
		for (int i = 0; i < SkillAlign.transform.childCount; i++)
		{
			if (SkillAlign.transform.GetChild(i).GetComponent<SkillButtonMain>().Skillbutton.Myskill.CharinfoSkilldata == Mybutton.Myskill.CharinfoSkilldata)
			{
				skillButton = SkillAlign.transform.GetChild(i).GetComponent<SkillButtonMain>().Skillbutton;
			}
		}
		foreach (CharInfoSkillData skillData in skillButton.CharData.Info.SkillDatas)
		{
			if (skillData == skillButton.Myskill.CharinfoSkilldata)
			{
				skillButton.CharData.Info.SkillDatas.Remove(skillData);
				break;
			}
		}
		skillButton.MainAni.Play("SkillButton_Waste");
		if (AllyCharacter.Info.BasicSkill != null)
		{
			AllyCharacter.Info.SkillDatas.Add(AllyCharacter.Info.BasicSkill.DeepClone());
			GameObject obj = UnityEngine.Object.Instantiate(SkillView);
			obj.transform.SetParent(SkillAlign.transform);
			Misc.UIInit(obj);
			obj.GetComponent<SkillButtonMain>().Skillbutton.CharStatView = true;
			obj.GetComponent<SkillButtonMain>().Skillbutton.InputData(AllyCharacter.Info.BasicSkill.CreateSkill(AllyCharacter, PlayData.TempBattleTeam));
			obj.GetComponent<SkillButtonMain>().Skillbutton.ClickDelegate = ToBasicSkill;
		}
		AllyCharacter.Info.BasicSkill = Mybutton.Myskill.CharinfoSkilldata.DeepClone();
		AllyCharacter.BasicSkill = AllyCharacter.Info.BasicSkill.CreateSkill(AllyCharacter, PlayData.TempBattleTeam);
		BasicSkillView.SkillInput(AllyCharacter.Info.BasicSkill, AllyCharacter, PlayData.TempBattleTeam);
		Init();
		ParamSkillNum.SetParameterValue("SkillNum", AllyCharacter.Skills.Count.ToString());
	}

	public void ForgetSkillSet(SkillButton Mybutton)
	{
		for (int i = 0; i < Mybutton.CharData.Info.SkillDatas.Count; i++)
		{
			if (Mybutton.Myskill.CharinfoSkilldata != null && Mybutton.CharData.Info.SkillDatas[i] == Mybutton.Myskill.CharinfoSkilldata)
			{
				Mybutton.CharData.Info.SkillDatas.RemoveAt(i);
				break;
			}
		}
		Mybutton.MainAni.Play("SkillButton_Waste");
		Init();
		ParamSkillNum.SetParameterValue("SkillNum", AllyCharacter.Skills.Count.ToString());
	}

	public void BasicSkillClick()
	{
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < SkillAlign.transform.childCount; i++)
		{
			if (!SkillAlign.transform.GetChild(i).GetComponent<SkillButtonMain>().Skillbutton.Myskill.MySkill.NoBasicSkill && SkillAlign.transform.GetChild(i).GetComponent<SkillButtonMain>().Skillbutton.Myskill.CharinfoSkilldata.SKillExtended == null)
			{
				list.Add(SkillAlign.transform.GetChild(i).GetComponent<SkillButtonMain>().Skillbutton.Myskill);
			}
		}
		SelectSkillList.NewSelectSkillList(back: true, ScriptLocalization.UI_CharInfo.ToBasic, list, BasicSkillSet);
	}

	public void ForgetSkill()
	{
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < SkillAlign.transform.childCount; i++)
		{
			if (SkillAlign.transform.GetChild(i).GetComponent<SkillButtonMain>().Skillbutton.Myskill.CharinfoSkilldata.SKillExtended == null)
			{
				list.Add(SkillAlign.transform.GetChild(i).GetComponent<SkillButtonMain>().Skillbutton.Myskill);
			}
		}
		foreach (Skill item in list)
		{
			if (item.CharinfoSkilldata.SKillExtended != null)
			{
				list.Remove(item);
			}
		}
		SelectSkillList.NewSelectSkillList(back: true, ScriptLocalization.UI_CharInfo.ForgetSkill, list, ForgetSkillSet, ManaView: true, HideButtonView: true, IsShowMySkill: true);
	}
}
