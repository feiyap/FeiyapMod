using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillToolTip : MonoBehaviour
{
	public TextMeshProUGUI Name;

	public TextMeshProUGUI MP;

	public Text MP2;

	public TextMeshProUGUI TargetType;

	public Image TargetTypeBack;

	public TextMeshProUGUI Desc;

	public Image SkillImage;

	public Transform PlusTooltip;

	public RectTransform MainTooltip;

	public VerticalLayoutGroup MainString;

	public Image IllustEdge;

	public Transform SEPos;

	public Image MpIcon;

	public GameObject MPIocnEffectObject;

	public GameObject MPIconObject;

	public Skill PlusSkillView;

	public bool ForceManaView;

	public ToolTipWindow.SkillTooltipValues Values;

	public Image SkillClassImage;

	public Sprite RareSkillLine;

	public Sprite DefaultSkillLine;

	public Sprite EnemyTarget;

	public Sprite MpQuick;

	public Sprite MpQuick_ColorBlindness;

	public Material EnforceMaterial;

	public Canvas[] LayerDownC;

	private void Start()
	{
	}

	private void Update()
	{
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (PlusSkillView != null && UnityEngine.Input.GetKeyDown(KeyCode.LeftShift))
			{
				ToolTipWindow.SkillToolTip(Values.ParentTransform, PlusSkillView, Values.data, Values.pivotx, Values.pivoty, Values.tooltipdestroy, Values.ViewSkill, ForceManaView: true);
			}
		}
		else if (PlusSkillView != null && UnityEngine.Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[6]))
		{
			ToolTipWindow.SkillToolTip(Values.ParentTransform, PlusSkillView, Values.data, Values.pivotx, Values.pivoty, Values.tooltipdestroy, Values.ViewSkill, ForceManaView: true);
		}
		if (PlusSkillView != null && UnityEngine.Input.GetKeyDown(GamepadManager.XBOX_LSTICK_KEY) && !GamepadManager.PadDelay)
		{
			ToolTipWindow.SkillToolTip(Values.ParentTransform, PlusSkillView, Values.data, Values.pivotx, Values.pivoty, Values.tooltipdestroy, Values.ViewSkill, ForceManaView: true);
		}
	}

	public void LayerDown()
	{
		for (int i = 0; i < LayerDownC.Length; i++)
		{
			LayerDownC[i].overrideSorting = false;
		}
	}

	public void Input(Skill Skill, Stat _stat, ToolTipWindow.SkillTooltipValues skillvalues, bool View = false, SkillPrefab sp = null)
	{
		Values = skillvalues;
		if (!string.IsNullOrEmpty(Values.SkillData.MySkill.PlusSkillView))
		{
			PlusSkillView = Skill.TempSkill(Values.SkillData.MySkill.PlusSkillView, Values.SkillData.Master, Values.SkillData.Master.MyTeam);
		}
		if (!Skill.BasicSkill && (Skill.MyButton == null || !Skill.MyButton.ManaView) && !ForceManaView)
		{
			MPIocnEffectObject.SetActive(value: false);
			MPIconObject.SetActive(value: false);
		}
		GDESkillData mySkill = Skill.MySkill;
		Name.text = "";
		if (sp == null)
		{
			GDECharacter_SkinData skinData;
			GDEVFXSkillData vFXSkillData = CharacterSkinData.GetVFXSkillData(Skill.Master.Info.KeyData, mySkill.KeyID, out skinData);
			string text = Skill.Image_Skill;
			if (!Misc.NullCheck(vFXSkillData) && vFXSkillData.SkillImage_Path.Count > 0)
			{
				text = vFXSkillData.SkillImage_Path[0];
				if (!Misc.NullCheck(skinData))
				{
					GDECharacter_SkinTypeData skinType = skinData.SkinType;
					if (skinType?.Key == GDEItemKeys.Character_SkinType_Swim)
					{
						Name.text = "<sprite name=SwimDLCIcon>";
					}
					_ = skinData.SkinType;
					if (skinType?.Key == GDEItemKeys.Character_SkinType_Casino)
					{
						Name.text = "<sprite name=CasinoDLCIcon>";
					}
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Stage, SkillImage);
			}
		}
		else
		{
			SkillImage.sprite = sp.SkillImage.sprite;
			if (sp.CharKey == "DLC_Swim")
			{
				if (CharacterSkinData.SwimDLCSkillKeyList.Contains(Skill.MySkill.KeyID) || CharacterSkinData.GetAllVFXSkills(2780000u).Any((GDEVFXSkillData v) => v.MySkill.KeyID == Skill.MySkill.KeyID))
				{
					Name.text = "<sprite name=SwimDLCIcon>";
				}
			}
			else if (sp.CharKey == "DLC_Casino" && (CharacterSkinData.CasinoDLCSkillKeyList.Contains(Skill.MySkill.KeyID) || CharacterSkinData.GetAllVFXSkills(3193720u).Any((GDEVFXSkillData v) => v.MySkill.KeyID == Skill.MySkill.KeyID)))
			{
				Name.text = "<sprite name=CasinoDLCIcon>";
			}
		}
		Name.text += mySkill.Name;
		if (Skill.Enforce)
		{
			Name.text += "+";
			Name.color = SkillButton.EnforceColor;
			Name.fontSharedMaterial = EnforceMaterial;
		}
		else if (Skill.Enforce_Weak || Skill.Enforce_CantUse)
		{
			Name.color = SkillButton.EnforceWeakColor;
		}
		int num = Skill.AP;
		if (View)
		{
			num = mySkill.UseAp;
		}
		MP.text = num.ToString();
		MP2.text = num.ToString();
		if (mySkill.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
		{
			IllustEdge.color = Misc.HexColor("D2E9EB");
			SkillClassImage.gameObject.SetActive(value: false);
		}
		if (mySkill.Category.Key == GDEItemKeys.SkillCategory_DefultSkill)
		{
			IllustEdge.color = Misc.HexColor("7B75AA");
			SkillClassImage.gameObject.SetActive(value: true);
			SkillClassImage.sprite = DefaultSkillLine;
		}
		if (mySkill.Rare || mySkill.User == "Lucy")
		{
			SkillClassImage.gameObject.SetActive(value: true);
			SkillClassImage.sprite = RareSkillLine;
		}
		TargetType.text = SkillTarget(Skill.TargetTypeKey);
		if (mySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy || mySkill.Target.Key == GDEItemKeys.s_targettype_enemy || mySkill.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom || mySkill.Target.Key == GDEItemKeys.s_targettype_random_enemy)
		{
			TargetTypeBack.sprite = EnemyTarget;
			TargetType.color = Color.white;
		}
		if (TargetType.text == "")
		{
			TargetTypeBack.gameObject.SetActive(value: false);
		}
		if (Skill.NotCount)
		{
			MpIcon.sprite = MpQuick;
			if (SaveManager.NowData.GameOptions.ColorBlindness)
			{
				MpIcon.sprite = MpQuick_ColorBlindness;
			}
		}
		string text2 = "";
		string text3 = "";
		for (int num2 = 0; num2 < Skill.AllExtendeds.Count; num2++)
		{
			if (Skill.AllExtendeds[num2].Data != null && Skill.AllExtendeds[num2].Data.Drop)
			{
				text2 += Skill.AllExtendeds[num2].Data.Name;
				if (Skill.Enforce)
				{
					text2 = Misc.InputColor(text2, ColorUtility.ToHtmlStringRGBA(SkillButton.EnforceColor));
				}
				else if (Skill.Enforce_Weak)
				{
					text2 = Misc.InputColor(text2, ColorUtility.ToHtmlStringRGBA(SkillButton.EnforceWeakColor));
				}
			}
		}
		if (text2 != "")
		{
			text2 += Misc.InputLine(30);
		}
		bool flag = false;
		if (mySkill.Effect_Target != null)
		{
			if (mySkill.Effect_Target.DMG_Per != 0 || mySkill.Effect_Target.DMG_Base != 0)
			{
				flag = true;
				text2 = text2 + ScriptLocalization.Battle_SkillTooltip.Damage + " ";
				text3 += Skill.TargetDamage;
				if (SaveManager.NowData.GameOptions.Description_Details)
				{
					bool flag2 = false;
					if (mySkill.Effect_Target.DMG_Per != 0 || mySkill.Effect_Target.DMG_Base != 0)
					{
						flag2 = true;
						text3 += " (";
					}
					if ((flag2 && mySkill.Effect_Target.DMG_Per != 0) || Skill.PlusSkillPerStat.Damage != 0)
					{
						text3 = text3 + (mySkill.Effect_Target.DMG_Per + Skill.PlusSkillPerStat.Damage) + "%";
					}
					if (flag2 && mySkill.Effect_Target.DMG_Per != 0 && (mySkill.Effect_Target.DMG_Base != 0 || Skill.PlusSkillBaseStat.Target_BaseDMG != 0 || Skill.TargetDamage_OnlyFinal != 0))
					{
						text3 += " + ";
					}
					if ((flag2 && Skill.PlusSkillBaseStat.Target_BaseDMG != 0) || Skill.TargetDamage_OnlyFinal != 0)
					{
						text3 = text3 + "<b>" + (mySkill.Effect_Target.DMG_Base + Skill.PlusSkillBaseStat.Target_BaseDMG + Skill.TargetDamage_OnlyFinal) + "</b>";
					}
					else if (flag2 && mySkill.Effect_Target.DMG_Base != 0)
					{
						text3 += mySkill.Effect_Target.DMG_Base;
					}
					if (flag2)
					{
						text3 += ")";
					}
				}
				text2 += ColorChange("FF7C34", text3);
				text3 = "";
				if (!mySkill.NODOD)
				{
					if (Skill.TeamAttack)
					{
						text2 = text2 + "\n" + ScriptLocalization.Battle_SkillTooltip.Hit + " ";
						text2 += ColorChange("FF7C34", (int)Misc.PerToNum(_stat.hit, (float)mySkill.Effect_Target.HIT + Skill.PlusSkillStat.hit) + "%");
					}
					else if (Skill.TargetTypeKey != GDEItemKeys.s_targettype_ally && Skill.TargetTypeKey != GDEItemKeys.s_targettype_all_ally && Skill.TargetTypeKey != GDEItemKeys.s_targettype_otherally)
					{
						text2 = text2 + "\n" + ScriptLocalization.Battle_SkillTooltip.Hit + " ";
						text2 += ColorChange("FF7C34", (int)Misc.PerToNum(_stat.hit, (float)mySkill.Effect_Target.HIT + Skill.PlusSkillStat.hit) + "%");
					}
				}
				text3 = "";
				text2 = text2 + "\n" + ScriptLocalization.Battle_SkillTooltip.Cri + " ";
				text3 = text3 + Skill.GetCriPer(null) + "%";
				text2 += ColorChange("FF7C34", text3);
			}
			if (Skill.TargetHeal != 0)
			{
				flag = true;
				text2 = ((!Skill.TargetForceHeal) ? (text2 + ScriptLocalization.Battle_SkillTooltip.Heal + " ") : (text2 + ScriptLocalization.Battle_SkillTooltip.ForceHeal + " "));
				text3 += (int)Misc.PerToNum(_stat.reg, mySkill.Effect_Target.HEAL_Per + Skill.PlusSkillPerStat.Heal) + mySkill.Effect_Target.HEAL_Base + Skill.PlusSkillBaseStat.Target_BaseHeal + Skill.TargetHeal_OnlyFinal;
				if (SaveManager.NowData.GameOptions.Description_Details)
				{
					bool flag3 = false;
					if (mySkill.Effect_Target.HEAL_Per != 0 || mySkill.Effect_Target.HEAL_Base != 0)
					{
						flag3 = true;
						text3 += " (";
					}
					if (flag3 && mySkill.Effect_Target.HEAL_Per != 0)
					{
						text3 = text3 + (mySkill.Effect_Target.HEAL_Per + Skill.PlusSkillPerStat.Heal) + "%";
					}
					if (flag3 && mySkill.Effect_Target.HEAL_Per != 0 && (mySkill.Effect_Target.HEAL_Base != 0 || Skill.PlusSkillBaseStat.Target_BaseHeal != 0 || Skill.TargetHeal_OnlyFinal != 0))
					{
						text3 += " + ";
					}
					if ((flag3 && Skill.PlusSkillBaseStat.Target_BaseHeal != 0) || Skill.TargetHeal_OnlyFinal != 0)
					{
						text3 = text3 + "<b>" + (mySkill.Effect_Target.HEAL_Base + Skill.PlusSkillBaseStat.Target_BaseHeal + Skill.TargetHeal_OnlyFinal) + "</b>";
					}
					else if (flag3 && mySkill.Effect_Target.HEAL_Base != 0)
					{
						text3 += mySkill.Effect_Target.HEAL_Base;
					}
					if (flag3)
					{
						text3 += ")";
					}
				}
				text2 += ColorChange("FF7C34", text3);
				text3 = "";
				text2 = text2 + "\n" + ScriptLocalization.Battle_SkillTooltip.Cri + " ";
				text3 = text3 + Skill.GetCriPer(null) + "%";
				text2 += ColorChange("FF7C34", text3);
			}
			else if (mySkill.Effect_Target.HEAL_MaxHpPer != 0)
			{
				flag = true;
				text2 = ((!Skill.TargetForceHeal) ? (text2 + ScriptLocalization.Battle_SkillTooltip.Heal + " ") : (text2 + ScriptLocalization.Battle_SkillTooltip.ForceHeal + " "));
				text3 += string.Format(ScriptLocalization.Battle_SkillTooltip.HealMaxHP, mySkill.Effect_Target.HEAL_MaxHpPer);
				text2 += ColorChange("FF7C34", text3);
				text3 = "";
				text2 = text2 + "\n" + ScriptLocalization.Battle_SkillTooltip.Cri + " ";
				text3 = text3 + (_stat.cri + (float)mySkill.Effect_Target.CRI + Skill.PlusSkillStat.cri) + "%";
				text2 += ColorChange("FF7C34", text3);
			}
		}
		bool flag4 = false;
		if (Skill.BasicOption && (BattleSystem.instance == null || Skill.BasicSkill))
		{
			flag4 = true;
		}
		if (Skill.MySkill.NoBasicSkill && BattleSystem.instance == null)
		{
			flag4 = true;
		}
		if (Skill.Fatal)
		{
			flag4 = true;
		}
		foreach (GDESkillKeywordData plusKeyWord in Skill.MySkill.PlusKeyWords)
		{
			PlusTooltipsView(plusKeyWord.Name, plusKeyWord.Desc);
		}
		bool flag5 = false;
		if (!string.IsNullOrEmpty(Skill.MySkill.PlusSkillView))
		{
			flag5 = true;
		}
		if (flag5)
		{
			PlusTooltipsView("<b>" + new GDESkillData(Skill.MySkill.PlusSkillView).Name + "</b>", ControlTooltip.InitText(6, ScriptLocalization.Battle_Keyword.PlusSkillView, "XBOX_LSTICK_KEY"));
		}
		if (Skill.MySkill.KeyID == GDEItemKeys.Skill_S_StoryGlitch)
		{
			Object.Instantiate(Resources.Load("StoryGlitch/GlitchSkilTooltip"), SkillImage.transform);
		}
		if (Skill.MySkill.KeyID != GDEItemKeys.Skill_S_StoryGlitch && (Skill.NotCount || Skill.AutoDelete >= 1 || Skill.NotCount || Skill.Disposable || Skill.isExcept || Skill.IsWaste || Skill.IgnoreTaunt || flag4 || Skill.Counting >= 1 || Skill.Track || Skill.TargetChainHeal || Skill.NoExchange || Skill.Fatal))
		{
			List<SKILLOPTION> list = new List<SKILLOPTION>();
			List<string> list2 = new List<string>();
			if (text2 != "" && flag)
			{
				text2 += Misc.InputLine(30);
			}
			if (Skill.BasicOption && (BattleSystem.instance == null || Skill.BasicSkill))
			{
				list2.Add(ColorChange("FF7C34", ScriptLocalization.Battle_Keyword.Basic));
				list.Add(SKILLOPTION.BASIC);
			}
			if (Skill.Fatal)
			{
				list2.Add(ColorChange("FF7C34", ScriptLocalization.Battle_Keyword.Fatal));
				list.Add(SKILLOPTION.FATAL);
			}
			if (Skill.TargetChainHeal)
			{
				list2.Add(ColorChange("FF7C34", new GDESkillKeywordData(GDEItemKeys.SkillKeyword_KeyWord_ChainHeal).Name));
				list.Add(SKILLOPTION.CHAINHEAL);
			}
			if (Skill.Counting >= 1)
			{
				list2.Add(ColorChange("FF7C34", ScriptLocalization.Battle_Keyword.Count + " " + Skill.Counting));
				list.Add(SKILLOPTION.COUNTING);
			}
			if (Skill.isExcept)
			{
				list2.Add(ColorChange("FF3535FF", ScriptLocalization.Battle_Keyword.Except));
				list.Add(SKILLOPTION.EXCEPT);
			}
			if (Skill.Disposable && !Skill.isExcept)
			{
				list2.Add(ColorChange("FF7C34", ScriptLocalization.Battle_Keyword.OneTime));
				list.Add(SKILLOPTION.ONETIME);
			}
			if (Skill.NotCount)
			{
				list2.Add(ColorChange("FF7C34", ScriptLocalization.Battle_Keyword.Quick));
				list.Add(SKILLOPTION.SWIFT);
			}
			if (Skill.Track)
			{
				list2.Add(ColorChange("FF7C34", ScriptLocalization.Battle_Keyword.Track));
				list.Add(SKILLOPTION.TRACK);
			}
			if (Skill.IgnoreTaunt)
			{
				list2.Add(ColorChange("FF7C34", ScriptLocalization.Battle_Keyword.IgnoreTaunt));
				list.Add(SKILLOPTION.IGNORETAUNT);
			}
			if (Skill.AutoDelete >= 1)
			{
				list2.Add(ColorChange("FF3535FF", string.Format(ScriptLocalization.Battle_Keyword.Autodelete, Skill.AutoDelete)));
			}
			if (Skill.NoExchange)
			{
				list2.Add(ColorChange("FF3535FF", ScriptLocalization.Battle_Keyword.Fixed));
				list.Add(SKILLOPTION.FIXED);
			}
			if (Skill.IsWaste && !Skill.NoExchange && !Skill.isExcept)
			{
				list2.Add(ColorChange("FF3535FF", ScriptLocalization.Battle_Keyword.Waste));
				list.Add(SKILLOPTION.VOID);
			}
			if (Skill.MySkill.NoBasicSkill && BattleSystem.instance == null)
			{
				list2.Add(ColorChange("FF3535FF", ScriptLocalization.Battle_Keyword.NoBasicSkill));
			}
			foreach (SKILLOPTION item in list)
			{
				PlusTooltipsView(item);
			}
			text2 += Misc.DesStringsRest(list2);
		}
		bool flag6 = Skill.IsVFX || (sp != null && sp.vData != null && !sp.vData.IsPlusSkill);
		if (!flag6)
		{
			flag6 = Skill.MyButton != null && Skill.MyButton.IsChangedSkill;
		}
		if (flag6)
		{
			VFXTooltipView();
		}
		if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule is SR_AllRandom && (PlayData.TSavedata.SpRule as SR_AllRandom).IsExistSkill(Skill))
		{
			LockTooltipView();
		}
		if (!mySkill.Description.IsEmpty() && mySkill.Description != " ")
		{
			if (text2 != "")
			{
				text2 += Misc.InputLine(30);
			}
			string text4 = mySkill.Description;
			if (SaveManager.Difficalty != 2 && text4.Contains("<Hard>"))
			{
				if (text4.Contains("</Hard>"))
				{
					string oldValue = text4.Substring(text4.IndexOf("<Hard>"), text4.IndexOf("</Hard>") - text4.IndexOf("<Hard>") + 7);
					text4 = text4.Replace(oldValue, "");
				}
				else
				{
					text4 = text4.Substring(0, text4.IndexOf("<Hard>"));
				}
			}
			else if (SaveManager.Difficalty == 2 && text4.Contains("<Hard>"))
			{
				text4 = text4.Replace("<Hard>", "<color=#FF0000><sprite=4>");
				text4 = text4.Replace("</Hard>", "</color>");
			}
			foreach (Skill_Extended allExtended in Skill.AllExtendeds)
			{
				bool flag7 = false;
				if (allExtended.Data == null)
				{
					flag7 = true;
				}
				if (allExtended.Data != null && string.IsNullOrEmpty(allExtended.Data.IsIcon_Path))
				{
					flag7 = true;
				}
				if (flag7)
				{
					text4 = allExtended.DescExtended(text4);
				}
			}
			text2 += ColorChange("BAB6EC", text4);
		}
		foreach (Skill_Extended allExtended2 in Skill.AllExtendeds)
		{
			if (allExtended2.ExtendedDes() == null)
			{
				continue;
			}
			bool flag8 = false;
			if (allExtended2.Data == null)
			{
				flag8 = true;
			}
			if (allExtended2.Data != null && string.IsNullOrEmpty(allExtended2.Data.IsIcon_Path))
			{
				flag8 = true;
			}
			if (flag8)
			{
				if (text2 != "" && allExtended2.ExtendedDes() != "")
				{
					text2 += Misc.InputLine(30);
				}
				text2 += allExtended2.ExtendedDes();
			}
		}
		List<BuffTag> list3 = new List<BuffTag>();
		List<BuffTag> list4 = new List<BuffTag>();
		foreach (Skill_Extended allExtended3 in Skill.AllExtendeds)
		{
			list3.AddRange(allExtended3.TargetBuff);
			list4.AddRange(allExtended3.SelfBuff);
		}
		list3 = Buff.BuffsSort(mySkill.Effect_Target, list3);
		list4 = Buff.BuffsSort(mySkill.Effect_Self, list4);
		List<BuffTag> list5 = new List<BuffTag>();
		list5.AddRange(list3);
		list5.AddRange(list4);
		foreach (BuffTag item2 in list5)
		{
			if (item2.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
			{
				item2.PlusTagPer = (int)Skill.PlusSkillStat.HIT_DOT + item2.PlusTagPer;
			}
			if (item2.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff)
			{
				item2.PlusTagPer = (int)Skill.PlusSkillStat.HIT_DEBUFF + item2.PlusTagPer;
			}
			if (item2.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
			{
				item2.PlusTagPer = (int)Skill.PlusSkillStat.HIT_CC + item2.PlusTagPer;
			}
		}
		foreach (Buff item3 in ViewBuffs(list3, Skill.Master))
		{
			GameObject obj = (GameObject)Object.Instantiate(Resources.Load("Prefebs/BuffToolTip"));
			obj.transform.SetParent(base.transform);
			obj.GetComponent<BuffTooltip>().Input(item3, 1);
			Misc.UIInit(obj);
		}
		foreach (Buff item4 in ViewBuffs(list4, Skill.Master))
		{
			GameObject obj2 = (GameObject)Object.Instantiate(Resources.Load("Prefebs/BuffToolTip"));
			obj2.transform.SetParent(base.transform);
			obj2.GetComponent<BuffTooltip>().Input(item4, 2);
			Misc.UIInit(obj2);
		}
		Desc.text = text2;
		if (Desc.text == "")
		{
			MainString.gameObject.SetActive(value: false);
		}
		foreach (Skill_Extended allExtended4 in Skill.AllExtendeds)
		{
			if (!allExtended4.ParticleOn || allExtended4.SkillParticleNoTooltip)
			{
				continue;
			}
			ParticleSystem[] componentsInChildren = Misc.UIInstAddressable(allExtended4.SkillParticleObject, SEPos, AddressableLoadManager.ManageType.Stage).GetComponentsInChildren<ParticleSystem>();
			foreach (ParticleSystem obj3 in componentsInChildren)
			{
				ParticleSystem.ShapeModule shape = obj3.shape;
				if (shape.shapeType == ParticleSystemShapeType.SingleSidedEdge)
				{
					shape.scale = new Vector3(1.45f, 1f, 1f);
					shape.position = new Vector3(0f, 0.95f, 0f);
				}
				else
				{
					shape.scale = new Vector3(440f, 280f);
				}
				obj3.GetComponent<Renderer>().sortingOrder = 85;
			}
		}
		if (Misc.ScreenDetectcheck(base.transform.GetComponent<RectTransform>()))
		{
			RectTransform component = GetComponent<RectTransform>();
			component.anchorMin = new Vector2(0f, 1f);
			component.anchorMax = new Vector2(0f, 1f);
			component.anchoredPosition = new Vector3(-240f, 1f, 0f);
		}
		if (PlayData.SpRuleCheck(typeof(SR_AllRandom)) && (PlayData.TSavedata.SpRule as SR_AllRandom).IsExistSkill(Skill))
		{
			Name.text += "<sprite name=LockIcon>";
		}
	}

	public void GetDescTooltip()
	{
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

	public void PlusTooltipsView(string Name, string Desc)
	{
		Name = "<b>" + Name + "</b>";
		GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load("Prefebs/ToolTipWindow"), PlusTooltip.transform);
		gameObject.GetComponent<ToolTipWindow>().Description.text = Name + "\n" + Desc;
		gameObject.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
		gameObject.GetComponent<ToolTipWindow>().Description.GetComponent<RectTransform>().sizeDelta = new Vector2(200f, gameObject.GetComponent<ToolTipWindow>().Description.GetComponent<RectTransform>().sizeDelta.y);
		gameObject.GetComponent<ToolTipWindow>().Description.fontSize = 19f;
		gameObject.transform.localPosition = Vector3.zero;
		ContentSizeFitter component = gameObject.GetComponent<ContentSizeFitter>();
		component.enabled = false;
		component.SetLayoutVertical();
		component.enabled = true;
		if (Misc.ScreenDetectcheck(gameObject.transform.GetComponent<RectTransform>()))
		{
			RectTransform component2 = PlusTooltip.GetComponent<RectTransform>();
			component2.anchorMin = new Vector2(0f, 1f);
			component2.anchorMax = new Vector2(0f, 1f);
			component2.anchoredPosition = new Vector3(-240f, 1f, 0f);
		}
	}

	public void VFXTooltipView()
	{
		GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load("Prefebs/ToolTipWindow"), PlusTooltip.transform);
		gameObject.GetComponent<ToolTipWindow>().Description.text = "<sprite name=SkinIcon> " + ScriptLocalization.Battle_Keyword.CutScene;
		gameObject.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
		gameObject.GetComponent<ToolTipWindow>().Description.GetComponent<RectTransform>().sizeDelta = new Vector2(200f, gameObject.GetComponent<ToolTipWindow>().Description.GetComponent<RectTransform>().sizeDelta.y);
		gameObject.GetComponent<ToolTipWindow>().Description.fontSize = 18f;
		gameObject.transform.localPosition = Vector3.zero;
		ContentSizeFitter component = gameObject.GetComponent<ContentSizeFitter>();
		component.enabled = false;
		component.SetLayoutVertical();
		component.enabled = true;
		if (Misc.ScreenDetectcheck(gameObject.transform.GetComponent<RectTransform>()))
		{
			RectTransform component2 = PlusTooltip.GetComponent<RectTransform>();
			component2.anchorMin = new Vector2(0f, 1f);
			component2.anchorMax = new Vector2(0f, 1f);
			component2.anchoredPosition = new Vector3(-240f, 1f, 0f);
		}
	}

	public void LockTooltipView()
	{
		GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load("Prefebs/ToolTipWindow"), PlusTooltip.transform);
		gameObject.GetComponent<ToolTipWindow>().Description.text = ScriptLocalization.System_Challenge_AllRandom.LockSkillTooltip;
		gameObject.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
		gameObject.GetComponent<ToolTipWindow>().Description.GetComponent<RectTransform>().sizeDelta = new Vector2(200f, gameObject.GetComponent<ToolTipWindow>().Description.GetComponent<RectTransform>().sizeDelta.y);
		gameObject.GetComponent<ToolTipWindow>().Description.fontSize = 19f;
		gameObject.transform.localPosition = Vector3.zero;
		ContentSizeFitter component = gameObject.GetComponent<ContentSizeFitter>();
		component.enabled = false;
		component.SetLayoutVertical();
		component.enabled = true;
		if (Misc.ScreenDetectcheck(gameObject.transform.GetComponent<RectTransform>()))
		{
			RectTransform component2 = PlusTooltip.GetComponent<RectTransform>();
			component2.anchorMin = new Vector2(0f, 1f);
			component2.anchorMax = new Vector2(0f, 1f);
			component2.anchoredPosition = new Vector3(-240f, 1f, 0f);
		}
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

	public static string ColorChange(string ColorCode, string Num)
	{
		return "<color=#" + ColorCode + ">" + Num + "</color>";
	}

	public static string SkillTarget(string TargetType)
	{
		if (TargetType == GDEItemKeys.s_targettype_ally)
		{
			return ScriptLocalization.Battle_Target.Ally;
		}
		if (TargetType == GDEItemKeys.s_targettype_all_ally)
		{
			return ScriptLocalization.Battle_Target.All_Ally;
		}
		if (TargetType == GDEItemKeys.s_targettype_all_enemy)
		{
			return ScriptLocalization.Battle_Target.All_Enemy;
		}
		if (TargetType == GDEItemKeys.s_targettype_enemy)
		{
			return ScriptLocalization.Battle_Target.Enemy;
		}
		if (TargetType == GDEItemKeys.s_targettype_enemy_PlusRandom)
		{
			return ScriptLocalization.Battle_Target.Enemy;
		}
		if (TargetType == GDEItemKeys.s_targettype_random_enemy)
		{
			return ScriptLocalization.Battle_Target.Random_Enemy;
		}
		if (TargetType == GDEItemKeys.s_targettype_self)
		{
			return ScriptLocalization.Battle_Target.Self;
		}
		if (TargetType == GDEItemKeys.s_targettype_eve)
		{
			return "이브의 대상";
		}
		if (TargetType == GDEItemKeys.s_targettype_otherally)
		{
			return ScriptLocalization.Battle_Target.OtherAlly;
		}
		if (TargetType == GDEItemKeys.s_targettype_deathally)
		{
			return "전투 불능 아군";
		}
		if (TargetType == GDEItemKeys.s_targettype_all)
		{
			return ScriptLocalization.Battle_Target.ALL;
		}
		if (TargetType == GDEItemKeys.s_targettype_all_onetarget)
		{
			return ScriptLocalization.Battle_Target.OneTarget;
		}
		if (TargetType == GDEItemKeys.s_targettype_skill)
		{
			return ScriptLocalization.Battle_Target.Skill;
		}
		if (TargetType == GDEItemKeys.s_targettype_allskill)
		{
			return ScriptLocalization.Battle_Target.AllSkill;
		}
		return "";
	}
}
