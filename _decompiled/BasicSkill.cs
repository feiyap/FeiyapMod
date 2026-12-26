using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BasicSkill : MonoBehaviour
{
	public Animator MainAni;

	public Animator MPAni;

	public Skill buttonData;

	public TextMeshProUGUI MP;

	public Transform tooltiptrnas;

	public bool interactable;

	public bool InActive;

	public bool ThisSkillUse;

	public Image SkillImage;

	public GameObject Glow;

	public GameObject Glow2;

	public GameObject Line;

	public Transform SEPos;

	public Image MPIcon;

	public Sprite OriginMP;

	public Sprite QuickMP;

	public Sprite QuickMP_ColorBlindness;

	public GameObject CoolDown;

	public TextMeshProUGUI CoolDownTurn;

	public int CoolDownNum;

	public RectTransform PadTarget;

	private float _lastClickTime;

	private void Start()
	{
	}

	private void Update()
	{
		if (buttonData == null)
		{
			return;
		}
		int aP_OverloadViewOnly = buttonData.AP_OverloadViewOnly;
		MP.text = aP_OverloadViewOnly.ToString();
		if (MainAni != null)
		{
			if (buttonData.BasicOption)
			{
				MainAni.SetBool("isBasic", value: true);
			}
			else
			{
				MainAni.SetBool("isBasic", value: false);
			}
		}
		if (BattleSystem.instance == null)
		{
			return;
		}
		if (Glow != null)
		{
			Glow.SetActive(value: true);
		}
		interactable = true;
		if (InActive)
		{
			interactable = false;
		}
		if (buttonData.Master.MyTeam.AP < aP_OverloadViewOnly)
		{
			interactable = false;
		}
		if (buttonData.Master.GetStat.Stun && !buttonData.CanUseStun)
		{
			interactable = false;
		}
		if (buttonData.NotAvailable)
		{
			interactable = false;
		}
		if (MainAni != null)
		{
			if (!BattleSystem.instance.ActWindow.On)
			{
				interactable = false;
			}
			else if (BattleSystem.instance.SelectedSkill == buttonData)
			{
				MainAni.SetBool("Using", value: true);
			}
			else if (BattleSystem.instance.SelectedSkill == null)
			{
				MainAni.SetBool("Using", value: false);
				if (interactable)
				{
					MainAni.SetBool("Enable", value: true);
				}
			}
			else if (BattleSystem.instance.SelectedSkill != null && BattleSystem.instance.SelectedSkill != buttonData)
			{
				MainAni.SetBool("Enable", value: false);
			}
		}
		else
		{
			interactable = false;
		}
		if (BattleSystem.instance != null && buttonData.Master != null && buttonData.Master.IsDead)
		{
			interactable = false;
		}
		if (buttonData.NotCount)
		{
			MPIcon.sprite = QuickMP;
			if (SaveManager.NowData.GameOptions.ColorBlindness)
			{
				MPIcon.sprite = QuickMP_ColorBlindness;
			}
		}
		else
		{
			MPIcon.sprite = OriginMP;
		}
		if (CoolDownNum >= 1)
		{
			if (!MainAni.GetBool("CoolDown"))
			{
				MainAni.SetBool("CoolDown", value: true);
			}
			CoolDownTurn.text = CoolDownNum.ToString();
		}
		else if (MainAni != null)
		{
			MainAni.SetBool("CoolDown", value: false);
		}
		foreach (Skill_Extended allExtended in buttonData.AllExtendeds)
		{
			allExtended.FixedUpdate();
			if (!allExtended.Terms())
			{
				interactable = false;
			}
		}
		if (MainAni != null)
		{
			if (!interactable)
			{
				MainAni.SetBool("Enable", value: false);
			}
			else
			{
				MainAni.SetBool("Enable", value: true);
			}
			MainAni.SetBool("On", !InActive);
		}
		if (Glow2 != null && Line != null)
		{
			if (BattleSystem.instance.TargetSelecting)
			{
				Glow2.SetActive(value: false);
				Line.SetActive(value: false);
			}
			else
			{
				Glow2.SetActive(value: true);
				Line.SetActive(value: true);
			}
		}
	}

	public void SkillInput(CharInfoSkillData inputBasicskill, BattleChar Input, BattleTeam Team)
	{
		Skill skill = new Skill();
		skill.Init(inputBasicskill, Input, Team);
		buttonData = skill.CloneSkill();
		if (buttonData.NotCount)
		{
			MPIcon.sprite = QuickMP;
			if (SaveManager.NowData.GameOptions.ColorBlindness)
			{
				MPIcon.sprite = QuickMP_ColorBlindness;
			}
		}
		else
		{
			MPIcon.sprite = OriginMP;
		}
		buttonData.BasicSkill = true;
		buttonData.BasicSkillButton = this;
		string text = CharacterSkinData.GetIllustChangePath(buttonData.Master.Info.KeyData, buttonData.MySkill.KeyID, 2);
		if (text.IsEmpty())
		{
			text = skill.Image_Basic;
		}
		if (!string.IsNullOrEmpty(text))
		{
			AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Character, SkillImage);
		}
		else
		{
			AddressableLoadManager.LoadAsyncAction(new GDESkillData(GDEItemKeys.Skill_ES_DefultAttack).Image_2_Path, AddressableLoadManager.ManageType.Character, SkillImage);
		}
		if (BattleSystem.instance == null)
		{
			Canvas[] componentsInChildren = GetComponentsInChildren<Canvas>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Object.Destroy(componentsInChildren[i]);
			}
		}
	}

	public void SkillInput(Skill skill)
	{
		if (buttonData != null)
		{
			foreach (Skill_Extended allExtended in buttonData.AllExtendeds)
			{
				if (allExtended.SkillParticleLive != null)
				{
					Object.Destroy(allExtended.SkillParticleLive);
				}
			}
		}
		buttonData = skill;
		buttonData.BasicSkill = true;
		buttonData.BasicSkillButton = this;
		if (buttonData.NotCount)
		{
			MPIcon.sprite = QuickMP;
			if (SaveManager.NowData.GameOptions.ColorBlindness)
			{
				MPIcon.sprite = QuickMP_ColorBlindness;
			}
		}
		else
		{
			MPIcon.sprite = OriginMP;
		}
		string text = CharacterSkinData.GetIllustChangePath(skill.Master.Info.KeyData, skill.MySkill.KeyID, 2);
		if (text.IsEmpty())
		{
			text = skill.Image_Basic;
		}
		if (!string.IsNullOrEmpty(text))
		{
			AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Character, SkillImage);
		}
		else
		{
			AddressableLoadManager.LoadAsyncAction(new GDESkillData(GDEItemKeys.Skill_ES_DefultAttack).Image_2_Path, AddressableLoadManager.ManageType.Character, SkillImage);
		}
		foreach (Skill_Extended allExtended2 in skill.AllExtendeds)
		{
			if (!string.IsNullOrEmpty(allExtended2.SkillParticleObject))
			{
				allExtended2.SkillParticleAdd();
			}
		}
	}

	public void PointerEnter()
	{
		if (buttonData == null)
		{
			return;
		}
		ToolTipWindow.SkillToolTip(tooltiptrnas, buttonData, buttonData.Master, 0, 0);
		if (BattleSystem.instance == null)
		{
			return;
		}
		if (interactable && buttonData.AP >= 1 && BattleSystem.instance != null && !BattleSystem.instance.TargetSelecting)
		{
			for (int num = buttonData.MyTeam.AP; num > buttonData.MyTeam.AP - buttonData.AP; num--)
			{
				BattleSystem.instance.ActWindow.APGroup.transform.GetChild(num - 1).GetComponent<Animator>().SetBool("Using", value: true);
			}
		}
		if (BattleSystem.instance != null && buttonData.Counting >= 1 && !BattleSystem.instance.TargetSelecting && BattleSystem.instance.ActWindow.On)
		{
			BattleSystem.instance.ActWindow.CountSkillPointEnter(buttonData);
		}
	}

	public void PointerExit()
	{
		ToolTipWindow.ToolTipDestroy();
		if (BattleSystem.instance == null)
		{
			return;
		}
		if (!BattleSystem.instance.TargetSelecting)
		{
			Animator[] crystals = BattleSystem.instance.ActWindow.Crystals;
			for (int i = 0; i < crystals.Length; i++)
			{
				crystals[i].SetBool("Using", value: false);
			}
		}
		if (BattleSystem.instance != null && buttonData.Counting >= 1 && !BattleSystem.instance.TargetSelecting)
		{
			BattleSystem.instance.ActWindow.CountSkillPointExit();
		}
	}

	public void Click()
	{
		if (Time.time - _lastClickTime < 0.15f)
		{
			return;
		}
		_lastClickTime = Time.time;
		if (BattleSystem.instance == null || !interactable)
		{
			return;
		}
		bool flag = true;
		if (BattleSystem.instance.TargetSelecting && buttonData == BattleSystem.instance.SelectedSkill)
		{
			ChildClear.Clear(BattleSystem.instance.ActWindow.ItemSkillView);
			BattleSystem.instance.TargetSelectCancel();
		}
		else if (BattleSystem.instance.TargetSelecting && !buttonData.BasicSkill && BattleSystem.instance.SelectedSkill.MySkill.Target.Key == GDEItemKeys.s_targettype_allskill)
		{
			BattleSystem.instance.SkillTargetAdd(buttonData);
		}
		else if (BattleSystem.instance.TargetSelecting && !buttonData.BasicSkill && BattleSystem.instance.SelectedSkill.MySkill.Target.Key == GDEItemKeys.s_targettype_skill)
		{
			if (buttonData == BattleSystem.instance.SelectedSkill)
			{
				return;
			}
			BattleSystem.instance.SkillTargetAdd(buttonData);
		}
		else if (interactable)
		{
			if (!BattleSystem.instance.TargetSelecting && buttonData.MySkill.Target.Key == GDEItemKeys.s_targettype_Misc)
			{
				BattleSystem.instance.SelectedSkill = buttonData;
				BattleSystem.instance.ActionAlly = buttonData.Master as BattleAlly;
				BattleSystem.instance.SkillTargetAdd(buttonData);
			}
			else if (buttonData.MySkill.Target.Key == GDEItemKeys.s_targettype_choiceskill)
			{
				BattleSystem.instance.TargetSelecting = true;
				BattleSystem.instance.SelectedSkill = buttonData;
				BattleSystem.instance.ActionAlly = buttonData.Master as BattleAlly;
				List<Skill> choiceSkillList = buttonData.ChoiceSkillList;
				foreach (Skill item in choiceSkillList)
				{
					item.CloneOther_AllExtendeds(buttonData);
				}
				BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(choiceSkillList, SkillButton.ChoiceSkill, ScriptLocalization.System_SkillSelect.EffectSelect, back: true, ManaView: false));
			}
			else if (!BattleSystem.instance.TargetSelecting)
			{
				buttonData.Master.BattleInfo.TargetSelect(buttonData, buttonData.Master);
			}
		}
		else
		{
			flag = false;
		}
		if (flag)
		{
			MasterAudio.PlaySound("SE_SkillClick");
		}
	}
}
