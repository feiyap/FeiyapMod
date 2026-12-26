using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillView : MonoBehaviour
{
	[Header("UI")]
	public Transform Align;

	public Image MainImage;

	public Image ManaImage;

	public TextMeshProUGUI ManaText;

	public Image Bar;

	public TextMeshProUGUI Name;

	public Image TargetBG;

	public TextMeshProUGUI Target;

	public TextMeshProUGUI Master;

	public TextMeshProUGUI Desc;

	[HideInInspector]
	public SKillCollection Main;

	[HideInInspector]
	public GDESkillData Data;

	[Header("Assets")]
	public Sprite Mana_Basic;

	public Sprite Mana_Quick;

	public Sprite Mana_Quick_ColorBlindness;

	public GameObject LineObj;

	public PlusSkillInfo PlusSkillObj;

	public Sprite CCIcon;

	public Sprite PainIcon;

	public Sprite DebuffIcon;

	public Sprite AllyBuffIcon;

	public Sprite SkillBar_Rare;

	public Sprite SkillBar_Public;

	public Sprite SkillBar_Normal;

	private List<GameObject> PlusList = new List<GameObject>();

	public List<GameObject> PageFlipBtn;

	public HorizontalLayoutGroup KeyAlign;

	private bool B_PlusSkillView;

	private int NowIndex;

	public GameObject RelativeBtnObj;

	public GameObject VFXIcon;

	private void Update()
	{
		RelativeBtnObj.SetActive(B_PlusSkillView);
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow) || Collections.Scroll > 0f)
			{
				LeftFlipBtnMouseClick();
			}
			if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow) || Collections.Scroll < 0f)
			{
				RightFlipBtnMouseClick();
			}
			if (Input.GetKeyDown(KeyCode.LeftShift))
			{
				OpenRelativeSkill();
			}
		}
		else
		{
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[2]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[2]) || Collections.Scroll > 0f)
			{
				LeftFlipBtnMouseClick();
			}
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[3]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[3]) || Collections.Scroll < 0f)
			{
				RightFlipBtnMouseClick();
			}
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[6]))
			{
				OpenRelativeSkill();
			}
		}
		if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_LEFT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_LEFT))
		{
			LeftFlipBtnMouseClick();
		}
		if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_RIGHT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_RIGHT))
		{
			RightFlipBtnMouseClick();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_LSTICK_KEY))
		{
			OpenRelativeSkill();
		}
	}

	public void Init(GDESkillData _data, int _index, SkillPrefab sp)
	{
		if (PlusList.Count > 0)
		{
			for (int i = 0; i < PlusList.Count; i++)
			{
				Object.Destroy(PlusList[i]);
			}
			PlusList.Clear();
		}
		Data = _data;
		NowIndex = _index;
		MainImage.sprite = sp.SkillImage.sprite;
		if (_data.NotCount)
		{
			if (SaveManager.NowData.GameOptions.ColorBlindness)
			{
				ManaImage.sprite = Mana_Quick_ColorBlindness;
			}
			else
			{
				ManaImage.sprite = Mana_Quick;
			}
		}
		else
		{
			ManaImage.sprite = Mana_Basic;
		}
		ManaImage.gameObject.SetActive(_data.UseAp >= 0);
		ManaText.text = _data.UseAp.ToString();
		VFXIcon.SetActive(_data.VFX || (sp.vData != null && !sp.vData.IsPlusSkill));
		Name.text = _data.Name;
		if (_data.Target.Key == GDEItemKeys.s_targettype_all_enemy || _data.Target.Key == GDEItemKeys.s_targettype_enemy || _data.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom || _data.Target.Key == GDEItemKeys.s_targettype_random_enemy)
		{
			Target.color = Misc.HexColor("B8101F");
		}
		else
		{
			Target.color = Misc.HexColor("B8EA56");
		}
		Target.text = Main.SkillTarget(_data.Target);
		if (Target.text == "")
		{
			Target.gameObject.SetActive(value: false);
		}
		else
		{
			Target.gameObject.SetActive(value: true);
		}
		if (_data.User.Contains("Lucy"))
		{
			if (_data.User == "Lucy")
			{
				Master.text = ScriptLocalization.System_Item.LucySkill;
				Bar.sprite = SkillBar_Rare;
			}
			if (_data.User == "LucyDraw")
			{
				Master.text = ScriptLocalization.System_Item.LucyDraw;
				Bar.sprite = SkillBar_Normal;
			}
			if (_data.User == "LucyCurse")
			{
				Master.text = ScriptLocalization.System_Item.LucyCurseSkill;
				Bar.sprite = SkillBar_Normal;
			}
			if (_data.Rare)
			{
				Master.text = ScriptLocalization.System_Item.LucyRareSkill;
				Bar.sprite = SkillBar_Rare;
			}
		}
		else if (_data.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
		{
			Master.text = ScriptLocalization.System_Item.PublicSkill;
			Bar.sprite = SkillBar_Public;
		}
		else if (_data.Rare)
		{
			Master.text = ScriptLocalization.System_Item.PartyRareSkill;
			Bar.sprite = SkillBar_Rare;
		}
		else
		{
			Master.text = ScriptLocalization.System_Item.PartySkill;
			Bar.sprite = SkillBar_Normal;
		}
		GDECharacterData gDECharacterData = new GDECharacterData(_data.User);
		if (gDECharacterData.Key.Contains("Lucy") || string.IsNullOrEmpty(gDECharacterData.Key))
		{
			gDECharacterData = new GDECharacterData("Azar");
		}
		BattleAlly battleAlly = PlayData.TempBattleChar(gDECharacterData);
		Skill skill = Skill.TempSkill(_data.Key, battleAlly, PlayData.TempBattleTeam);
		Stat getStat = battleAlly.GetStat;
		string text = "";
		string text2 = "";
		for (int j = 0; j < skill.AllExtendeds.Count; j++)
		{
			if (skill.AllExtendeds[j].Data != null && skill.AllExtendeds[j].Data.Drop)
			{
				text += skill.AllExtendeds[j].Data.Name;
			}
		}
		if (text != "")
		{
			text += Misc.InputLine(30);
		}
		bool flag = false;
		if (_data.Effect_Target != null)
		{
			if (skill.TargetDamage != 0)
			{
				flag = true;
				text = text + ScriptLocalization.Battle_SkillTooltip.Damage + " ";
				text2 += skill.TargetDamage;
				if (SaveManager.NowData.GameOptions.Description_Details)
				{
					bool flag2 = false;
					if (_data.Effect_Target.DMG_Per != 0 || _data.Effect_Target.DMG_Base != 0)
					{
						flag2 = true;
						text2 += " (";
					}
					if (_data.Effect_Target.DMG_Per != 0 || skill.PlusSkillPerStat.Damage != 0)
					{
						text2 = text2 + (_data.Effect_Target.DMG_Per + skill.PlusSkillPerStat.Damage) + "%";
					}
					if (_data.Effect_Target.DMG_Per != 0 && (_data.Effect_Target.DMG_Base != 0 || skill.PlusSkillBaseStat.Target_BaseDMG != 0 || skill.TargetDamage_OnlyFinal != 0))
					{
						text2 += " + ";
					}
					if (skill.PlusSkillBaseStat.Target_BaseDMG != 0 || skill.TargetDamage_OnlyFinal != 0)
					{
						text2 = text2 + "<b>" + (_data.Effect_Target.DMG_Base + skill.PlusSkillBaseStat.Target_BaseDMG + skill.TargetDamage_OnlyFinal) + "</b>";
					}
					else if (_data.Effect_Target.DMG_Base != 0)
					{
						text2 += _data.Effect_Target.DMG_Base;
					}
					if (flag2)
					{
						text2 += ")";
					}
				}
				text += SkillToolTip.ColorChange("FF7C34", text2);
				text2 = "";
				if (!_data.NODOD)
				{
					if (skill.TeamAttack)
					{
						text = text + "\n" + ScriptLocalization.Battle_SkillTooltip.Hit + " ";
						text += SkillToolTip.ColorChange("FF7C34", (int)Misc.PerToNum(getStat.hit, (float)_data.Effect_Target.HIT + skill.PlusSkillStat.hit) + "%");
					}
					else if (skill.TargetTypeKey != GDEItemKeys.s_targettype_ally && skill.TargetTypeKey != GDEItemKeys.s_targettype_all_ally && skill.TargetTypeKey != GDEItemKeys.s_targettype_otherally)
					{
						text = text + "\n" + ScriptLocalization.Battle_SkillTooltip.Hit + " ";
						text += SkillToolTip.ColorChange("FF7C34", (int)Misc.PerToNum(getStat.hit, (float)_data.Effect_Target.HIT + skill.PlusSkillStat.hit) + "%");
					}
				}
				text2 = "";
				text = text + "\n" + ScriptLocalization.Battle_SkillTooltip.Cri + " ";
				text2 = text2 + skill.GetCriPer(null) + "%";
				text += SkillToolTip.ColorChange("FF7C34", text2);
			}
			if (skill.TargetHeal != 0)
			{
				flag = true;
				text = ((!skill.TargetForceHeal) ? (text + ScriptLocalization.Battle_SkillTooltip.Heal + " ") : (text + ScriptLocalization.Battle_SkillTooltip.ForceHeal + " "));
				text2 += (int)Misc.PerToNum(getStat.reg, _data.Effect_Target.HEAL_Per + skill.PlusSkillPerStat.Heal) + _data.Effect_Target.HEAL_Base + skill.PlusSkillBaseStat.Target_BaseHeal;
				if (SaveManager.NowData.GameOptions.Description_Details)
				{
					bool flag3 = false;
					if (_data.Effect_Target.HEAL_Per != 0 || _data.Effect_Target.HEAL_Base != 0)
					{
						flag3 = true;
						text2 += " (";
					}
					if (_data.Effect_Target.HEAL_Per != 0)
					{
						text2 = text2 + (_data.Effect_Target.HEAL_Per + skill.PlusSkillPerStat.Heal) + "%";
					}
					if (_data.Effect_Target.HEAL_Per != 0 && (_data.Effect_Target.HEAL_Base != 0 || skill.PlusSkillBaseStat.Target_BaseHeal != 0 || skill.TargetHeal_OnlyFinal != 0))
					{
						text2 += " + ";
					}
					if (skill.PlusSkillBaseStat.Target_BaseHeal != 0 || skill.TargetHeal_OnlyFinal != 0)
					{
						text2 = text2 + "<b>" + (_data.Effect_Target.HEAL_Base + skill.PlusSkillBaseStat.Target_BaseHeal + skill.TargetHeal_OnlyFinal) + "</b>";
					}
					else if (_data.Effect_Target.HEAL_Base != 0)
					{
						text2 += _data.Effect_Target.HEAL_Base;
					}
					if (flag3)
					{
						text2 += ")";
					}
				}
				text += SkillToolTip.ColorChange("FF7C34", text2);
				text2 = "";
				text = text + "\n" + ScriptLocalization.Battle_SkillTooltip.Cri + " ";
				text2 = text2 + skill.GetCriPer(null) + "%";
				text += SkillToolTip.ColorChange("FF7C34", text2);
			}
			else if (_data.Effect_Target.HEAL_MaxHpPer != 0)
			{
				flag = true;
				text = ((!skill.TargetForceHeal) ? (text + ScriptLocalization.Battle_SkillTooltip.Heal + " ") : (text + ScriptLocalization.Battle_SkillTooltip.ForceHeal + " "));
				text2 += string.Format(ScriptLocalization.Battle_SkillTooltip.HealMaxHP, _data.Effect_Target.HEAL_MaxHpPer);
				text += SkillToolTip.ColorChange("FF7C34", text2);
				text2 = "";
				text = text + "\n" + ScriptLocalization.Battle_SkillTooltip.Cri + " ";
				text2 = text2 + (getStat.cri + (float)_data.Effect_Target.CRI + skill.PlusSkillStat.cri) + "%";
				text += SkillToolTip.ColorChange("FF7C34", text2);
			}
		}
		Desc.text = text;
		bool flag4 = false;
		if (skill.BasicOption && (BattleSystem.instance == null || skill.BasicSkill))
		{
			flag4 = true;
		}
		if (skill.MySkill.NoBasicSkill && BattleSystem.instance == null)
		{
			flag4 = true;
		}
		if (skill.Fatal)
		{
			flag4 = true;
		}
		if (!Data.Description.IsEmpty() && Data.Description != " ")
		{
			if (text != "")
			{
				text += Misc.InputLine(30);
			}
			string text3 = Data.Description;
			if (SaveManager.Difficalty != 2 && text3.Contains("<Hard>"))
			{
				if (text3.Contains("</Hard>"))
				{
					string oldValue = text3.Substring(text3.IndexOf("<Hard>"), text3.IndexOf("</Hard>") - text3.IndexOf("<Hard>") + 7);
					text3 = text3.Replace(oldValue, "");
				}
				else
				{
					text3 = text3.Substring(0, text3.IndexOf("<Hard>"));
				}
			}
			else if (SaveManager.Difficalty == 2 && text3.Contains("<Hard>"))
			{
				text3 = text3.Replace("<Hard>", "<color=#FF0000><sprite=4>");
				text3 = text3.Replace("</Hard>", "</color>");
			}
			foreach (Skill_Extended allExtended in skill.AllExtendeds)
			{
				bool flag5 = false;
				if (allExtended.Data == null)
				{
					flag5 = true;
				}
				if (allExtended.Data != null && string.IsNullOrEmpty(allExtended.Data.IsIcon_Path))
				{
					flag5 = true;
				}
				if (flag5)
				{
					text3 = allExtended.DescExtended(text3);
				}
			}
			text += SkillToolTip.ColorChange("BAB6EC", text3);
		}
		foreach (Skill_Extended allExtended2 in skill.AllExtendeds)
		{
			if (allExtended2.ExtendedDes() == null)
			{
				continue;
			}
			bool flag6 = false;
			if (allExtended2.Data == null)
			{
				flag6 = true;
			}
			if (allExtended2.Data != null && string.IsNullOrEmpty(allExtended2.Data.IsIcon_Path))
			{
				flag6 = true;
			}
			if (flag6)
			{
				if (text != "" && allExtended2.ExtendedDes() != "")
				{
					text += Misc.InputLine(30);
				}
				text += allExtended2.ExtendedDes();
			}
		}
		List<BuffTag> list = new List<BuffTag>();
		List<BuffTag> list2 = new List<BuffTag>();
		foreach (Skill_Extended allExtended3 in skill.AllExtendeds)
		{
			list.AddRange(allExtended3.TargetBuff);
			list2.AddRange(allExtended3.SelfBuff);
		}
		list = Buff.BuffsSort(Data.Effect_Target, list);
		list2 = Buff.BuffsSort(Data.Effect_Self, list2);
		List<BuffTag> list3 = new List<BuffTag>();
		list3.AddRange(list);
		list3.AddRange(list2);
		foreach (BuffTag item in list3)
		{
			if (item.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
			{
				item.PlusTagPer = (int)skill.PlusSkillStat.HIT_DOT + item.PlusTagPer;
			}
			if (item.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff)
			{
				item.PlusTagPer = (int)skill.PlusSkillStat.HIT_DEBUFF + item.PlusTagPer;
			}
			if (item.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
			{
				item.PlusTagPer = (int)skill.PlusSkillStat.HIT_CC + item.PlusTagPer;
			}
		}
		foreach (Buff item2 in ViewBuffs(list, skill.Master))
		{
			BuffDataInput(item2, 1);
		}
		foreach (Buff item3 in ViewBuffs(list2, skill.Master))
		{
			BuffDataInput(item3, 2);
		}
		foreach (GDESkillKeywordData plusKeyWord in skill.MySkill.PlusKeyWords)
		{
			PlusTooltipsView(plusKeyWord.Name, plusKeyWord.Desc);
		}
		if (skill.NotCount || skill.AutoDelete >= 1 || skill.NotCount || skill.Disposable || skill.isExcept || skill.IsWaste || skill.IgnoreTaunt || flag4 || skill.Counting >= 1 || skill.Track || skill.TargetChainHeal || skill.NoExchange || skill.Fatal)
		{
			List<SKILLOPTION> list4 = new List<SKILLOPTION>();
			List<string> list5 = new List<string>();
			if (text != "" && flag)
			{
				text += Misc.InputLine(30);
			}
			if (skill.BasicOption && (BattleSystem.instance == null || skill.BasicSkill))
			{
				list5.Add(SkillToolTip.ColorChange("FF7C34", ScriptLocalization.Battle_Keyword.Basic));
				list4.Add(SKILLOPTION.BASIC);
			}
			if (skill.Fatal)
			{
				list5.Add(SkillToolTip.ColorChange("FF7C34", ScriptLocalization.Battle_Keyword.Fatal));
				list4.Add(SKILLOPTION.FATAL);
			}
			if (skill.TargetChainHeal)
			{
				list5.Add(SkillToolTip.ColorChange("FF7C34", new GDESkillKeywordData(GDEItemKeys.SkillKeyword_KeyWord_ChainHeal).Name));
				list4.Add(SKILLOPTION.CHAINHEAL);
			}
			if (skill.Counting >= 1)
			{
				list5.Add(SkillToolTip.ColorChange("FF7C34", ScriptLocalization.Battle_Keyword.Count + " " + skill.Counting));
				list4.Add(SKILLOPTION.COUNTING);
			}
			if (skill.isExcept)
			{
				list5.Add(SkillToolTip.ColorChange("FF3535FF", ScriptLocalization.Battle_Keyword.Except));
				list4.Add(SKILLOPTION.EXCEPT);
			}
			if (skill.Disposable && !skill.isExcept)
			{
				list5.Add(SkillToolTip.ColorChange("FF7C34", ScriptLocalization.Battle_Keyword.OneTime));
				list4.Add(SKILLOPTION.ONETIME);
			}
			if (skill.NotCount)
			{
				list5.Add(SkillToolTip.ColorChange("FF7C34", ScriptLocalization.Battle_Keyword.Quick));
				list4.Add(SKILLOPTION.SWIFT);
			}
			if (skill.Track)
			{
				list5.Add(SkillToolTip.ColorChange("FF7C34", ScriptLocalization.Battle_Keyword.Track));
				list4.Add(SKILLOPTION.TRACK);
			}
			if (skill.IgnoreTaunt)
			{
				list5.Add(SkillToolTip.ColorChange("FF7C34", ScriptLocalization.Battle_Keyword.IgnoreTaunt));
				list4.Add(SKILLOPTION.IGNORETAUNT);
			}
			if (skill.AutoDelete >= 1)
			{
				list5.Add(SkillToolTip.ColorChange("FF3535FF", string.Format(ScriptLocalization.Battle_Keyword.Autodelete, skill.AutoDelete)));
			}
			if (skill.NoExchange)
			{
				list5.Add(SkillToolTip.ColorChange("FF3535FF", ScriptLocalization.Battle_Keyword.Fixed));
				list4.Add(SKILLOPTION.FIXED);
			}
			if (skill.IsWaste && !skill.NoExchange && !skill.isExcept)
			{
				list5.Add(SkillToolTip.ColorChange("FF3535FF", ScriptLocalization.Battle_Keyword.Waste));
				list4.Add(SKILLOPTION.VOID);
			}
			if (skill.MySkill.NoBasicSkill && BattleSystem.instance == null)
			{
				list5.Add(SkillToolTip.ColorChange("FF3535FF", ScriptLocalization.Battle_Keyword.NoBasicSkill));
			}
			foreach (SKILLOPTION item4 in list4)
			{
				PlusTooltipsView(item4);
			}
			text = string.Concat(Misc.DesStringsRest(list5) + "\n", text);
		}
		B_PlusSkillView = false;
		if (!string.IsNullOrEmpty(skill.MySkill.PlusSkillView))
		{
			B_PlusSkillView = true;
		}
		if (B_PlusSkillView)
		{
			PlusTooltipsView("<b>" + ScriptLocalization.UI_Collections_SkillInfo.ShowRelativeSkill + " : " + new GDESkillData(skill.MySkill.PlusSkillView).Name + "</b>", "");
		}
		Desc.text = text;
		LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)Align);
	}

	private void OnEnable()
	{
		GamepadManager.LayoutStop = true;
	}

	private void OnDisable()
	{
		GamepadManager.LayoutStop = false;
	}

	public void OpenRelativeSkill()
	{
		if (!B_PlusSkillView)
		{
			return;
		}
		string plusSkillView = Data.PlusSkillView;
		SkillPrefab skillPrefab = null;
		foreach (GameObject nowSkill in Main.NowSkills)
		{
			SkillPrefab component = nowSkill.GetComponent<SkillPrefab>();
			if ((bool)component && !component.IsEmpty && component.IsPlusSkill && component.Data.Key == plusSkillView)
			{
				skillPrefab = component;
				break;
			}
		}
		if (skillPrefab != null)
		{
			skillPrefab.SkillViewOn();
		}
	}

	private void BuffDataInput(Buff buff, int viewtarget = 0)
	{
		PlusSkillInfo plusSkillInfo = PlusTooltipsView(buff.BuffData.Name, buff.BuffData.Description, isBuff: true);
		if (buff.BuffData.Debuff)
		{
			if (buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
			{
				plusSkillInfo.TypeImage.sprite = CCIcon;
			}
			else if (buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
			{
				plusSkillInfo.TypeImage.sprite = PainIcon;
			}
			else if (buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff)
			{
				plusSkillInfo.TypeImage.sprite = DebuffIcon;
			}
		}
		else
		{
			plusSkillInfo.TypeImage.sprite = AllyBuffIcon;
		}
		if (buff.LifeTime > 0)
		{
			plusSkillInfo.BuffRemain.gameObject.SetActive(value: true);
			plusSkillInfo.BuffRemain.text = buff.LifeTime.ToString();
		}
		plusSkillInfo.BuffRemain.gameObject.SetActive(!buff.TimeUseless);
		plusSkillInfo.InfiniteObj.SetActive(buff.TimeUseless);
		plusSkillInfo.Desc.text = Buff.BuffDes(buff, viewtarget);
	}

	public void PlusTooltipsView(SKILLOPTION so)
	{
		string text = "";
		string desc = "";
		switch (so)
		{
		case SKILLOPTION.FATAL:
			text = "<b>" + ScriptLocalization.Battle_Keyword.Fatal + "</b>";
			desc = ScriptLocalization.Battle_Keyword.Fatal_Desc;
			break;
		case SKILLOPTION.COUNTING:
			text = "<b>" + ScriptLocalization.Battle_Keyword.Count + "</b>";
			desc = ScriptLocalization.Battle_Keyword.Count_Desc;
			break;
		case SKILLOPTION.BASIC:
			text = "<b>" + ScriptLocalization.Battle_Keyword.Basic + "</b>";
			desc = ScriptLocalization.Battle_Keyword.Basic_Desc;
			break;
		case SKILLOPTION.EXCEPT:
			text = "<b>" + ScriptLocalization.Battle_Keyword.Except + "</b>";
			desc = ScriptLocalization.Battle_Keyword.Except_Desc;
			break;
		case SKILLOPTION.FIXED:
			text = "<b>" + ScriptLocalization.Battle_Keyword.Fixed + "</b>";
			desc = ScriptLocalization.Battle_Keyword.Fixed_Desc;
			break;
		case SKILLOPTION.ONETIME:
			text = "<b>" + ScriptLocalization.Battle_Keyword.OneTime + "</b>";
			desc = ScriptLocalization.Battle_Keyword.OneTime_Desc;
			break;
		case SKILLOPTION.SWIFT:
			text = "<b>" + ScriptLocalization.Battle_Keyword.Quick + "</b>";
			desc = ((SaveManager.NowData.GameOptions.Difficulty != 1) ? ScriptLocalization.Battle_Keyword.Quick_Desc : ScriptLocalization.Battle_Keyword.Quick_Desc_Casual);
			break;
		case SKILLOPTION.VOID:
			text = "<b>" + ScriptLocalization.Battle_Keyword.Waste + "</b>";
			desc = ScriptLocalization.Battle_Keyword.Waste_Desc;
			break;
		case SKILLOPTION.IGNORETAUNT:
			text = "<b>" + ScriptLocalization.Battle_Keyword.IgnoreTaunt + "</b>";
			desc = ScriptLocalization.Battle_Keyword.IgnoreTaunt_Desc;
			break;
		case SKILLOPTION.TRACK:
			text = "<b>" + ScriptLocalization.Battle_Keyword.Track + "</b>";
			desc = ScriptLocalization.Battle_Keyword.Track_Desc;
			break;
		case SKILLOPTION.CHAINHEAL:
		{
			GDESkillKeywordData gDESkillKeywordData = new GDESkillKeywordData(GDEItemKeys.SkillKeyword_KeyWord_ChainHeal);
			text = "<b>" + gDESkillKeywordData.Name + "</b>";
			desc = gDESkillKeywordData.Desc;
			break;
		}
		}
		PlusTooltipsView(text, desc);
	}

	private PlusSkillInfo PlusTooltipsView(string Name, string Desc, bool isBuff = false)
	{
		GameObject item = Object.Instantiate(LineObj, Align);
		PlusSkillInfo plusSkillInfo = Object.Instantiate(PlusSkillObj, Align);
		plusSkillInfo.Desc.text = Name + "\n" + Desc;
		plusSkillInfo.TypeImage.gameObject.SetActive(isBuff);
		plusSkillInfo.BuffRemain.gameObject.SetActive(isBuff);
		PlusList.Add(item);
		PlusList.Add(plusSkillInfo.gameObject);
		return plusSkillInfo;
	}

	public List<Buff> ViewBuffs(List<BuffTag> SkillBuffs, BattleChar Master)
	{
		List<Buff> list = new List<Buff>();
		int num = 0;
		foreach (BuffTag SkillBuff in SkillBuffs)
		{
			if (!SkillBuff.BuffData.Hide)
			{
				GDEBuffData gDEBuffData = new GDEBuffData(SkillBuff.BuffData.Key);
				bool flag = false;
				foreach (Buff item in list)
				{
					if (item.BuffData.Key == gDEBuffData.Key)
					{
						int num2 = gDEBuffData.MaxStack;
						if (gDEBuffData.MaxStack <= 0)
						{
							num2 = 1;
						}
						if (item.StackNum >= num2)
						{
							item.StackInfo.RemoveAt(0);
						}
						StackBuff stackBuff = new StackBuff();
						stackBuff.RemainTime = (int)gDEBuffData.LifeTime;
						stackBuff.UseState = Master;
						item.StackInfo.Add(stackBuff);
						item.FirstTurn = false;
						item.Init();
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					Buff buff = Buff.DataToBuff(gDEBuffData, null, Master, -1, view: true);
					buff.PlusTagPer = SkillBuff.PlusTagPer;
					list.Add(buff);
				}
			}
			num++;
		}
		return list;
	}

	public void LeftFlipBtnMouseOver()
	{
		PageFlipBtn[0].transform.localScale = new Vector3(1.15f, 1.15f, 1.15f);
	}

	public void LeftFlipBtnMouseExit()
	{
		PageFlipBtn[0].transform.localScale = new Vector3(1f, 1f, 1f);
	}

	public void RightFlipBtnMouseOver()
	{
		PageFlipBtn[1].transform.localScale = new Vector3(1.15f, 1.15f, 1.15f);
	}

	public void RightFlipBtnMouseExit()
	{
		PageFlipBtn[1].transform.localScale = new Vector3(1f, 1f, 1f);
	}

	public void LeftFlipBtnMouseClick()
	{
		NowIndex--;
		if (NowIndex < 0)
		{
			NowIndex = 0;
		}
		else if (Main.NowSkills[NowIndex].GetComponent<SkillPrefab>().IsUnknown)
		{
			LeftFlipBtnMouseClick();
		}
		else if (Main.NowSkills[NowIndex].GetComponent<SkillPrefab>().IsEmpty)
		{
			LeftFlipBtnMouseClick();
		}
		else
		{
			Main.OnPointerClick(Main.NowSkills[NowIndex].GetComponent<SkillPrefab>().Data, NowIndex, Main.NowSkills[NowIndex].GetComponent<SkillPrefab>());
		}
	}

	public void RightFlipBtnMouseClick()
	{
		NowIndex++;
		if (NowIndex > Main.NowSkills.Count - 1)
		{
			NowIndex = Main.NowSkills.Count - 1;
		}
		else if (Main.NowSkills[NowIndex].GetComponent<SkillPrefab>().IsUnknown)
		{
			RightFlipBtnMouseClick();
		}
		else if (Main.NowSkills[NowIndex].GetComponent<SkillPrefab>().IsEmpty)
		{
			RightFlipBtnMouseClick();
		}
		else
		{
			Main.OnPointerClick(Main.NowSkills[NowIndex].GetComponent<SkillPrefab>().Data, NowIndex, Main.NowSkills[NowIndex].GetComponent<SkillPrefab>());
		}
	}
}
