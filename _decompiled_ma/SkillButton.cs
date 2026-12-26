using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SkillButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public delegate IEnumerator SkillClickDel_Ienum(SkillButton Mybutton);

	public delegate void SkillClickDel(SkillButton Mybutton);

	public Skill Myskill;

	private BattleChar _BeforeChardata;

	public BattleChar CharData;

	public Transform Face;

	public Image FaceBackImg;

	public GameObject FaceObj;

	public Image Face_Small;

	public Image Face_Big;

	public TextMeshProUGUI Name;

	public TextMeshProUGUI MP;

	public Text AutoDelete;

	public Animator MainAni;

	public bool dummy;

	public bool isBattleMainSkills;

	public bool BeforeWaste;

	public bool CanWaste;

	public GameObject WasteButton;

	public bool interactable;

	public bool BClickWaste;

	public Animator Ani;

	public Animator MPAni;

	public Transform TargetPos;

	public Image SEImage;

	private Image CharFace;

	public Image Window;

	public Image WindowFace;

	public Image FaceLine;

	public Image SkillImage;

	public Transform SEPos;

	public CanvasGroup imagefade;

	public Sprite btn_public;

	public Sprite btn_public_line;

	public Sprite btn_defult;

	public Sprite btn_defult_line;

	public Sprite btn_Rare;

	public Sprite btn_Rare_line;

	public Delegate ClickEvent;

	public SkillButtonMain MainButton;

	public Animator TrashAni;

	public GameObject BattleUseGlow;

	public Transform SkillBuffCaution;

	public List<BuffObject> SkillBuffList = new List<BuffObject>();

	public Image MPIcon;

	public Image MPLight;

	public Sprite OriginMP;

	public Sprite QuickMP;

	public Sprite QuickMP_ColorBlindness;

	public Sprite OriginMP_Additive;

	public Sprite QuickMP_Additive;

	public Sprite QuickMP_ColorBlindness_Additive;

	public GameObject Counting;

	public TextMeshProUGUI CountingText;

	public CastingSkill castskill;

	public bool IsNowCasting;

	public int CountingLeft;

	public bool CharStatView;

	public GameObject OneTimeUseeffect;

	public GameObject MpEffectObject;

	public GameObject MpIconObject;

	public bool IsUseBig;

	public Image SkillTypeImage;

	public Image TargetImage;

	public RectTransform FaceBackPos;

	public TextMeshProUGUI TargetText;

	public Sprite EnemyTargetSprite;

	public Sprite RareSkill;

	public CharInfoSkillData CharInfoSkillD;

	public Material EnforceMaterial;

	public GameObject CharStatCollider;

	public Sprite DefaultSkillSprite;

	public Sprite DefaultSkillSprite_button;

	public EnemyCastingLineV2 CastingLine;

	private EnemyCastingLineV2 CastingLineObj;

	private bool _Manaview = true;

	public bool Cuteffect;

	public bool AlreadyWasted;

	public bool ColorIsRed;

	public bool ColorisGray;

	public GameObject FaceFade;

	public GameObject CastingArrowObj;

	public SkillButtonCapture CaptureObject;

	public Image CaptureImageLeft;

	public Image CaptureImageRight;

	public Transform CastingEffectTr;

	public Transform ShinyEffectTr;

	public GameObject ShinyEffectPrefab;

	private GameObject ShinyEffectObj;

	public RectTransform PadBoxTr;

	public Transform TooltipTr;

	[HideInInspector]
	public bool IsChangedSkill;

	private bool isNotSkillWindowParent;

	public static Color EnforceWeakColor = new Color(0.77f, 0.066f, 0.18f);

	public static Color EnforceColor = new Color(0.76f, 0.95f, 0.27f);

	public SkillClickDel_Ienum ClickDelegate_Ienum;

	public SkillClickDel ClickDelegate;

	public bool ManaView
	{
		get
		{
			return _Manaview;
		}
		set
		{
			_Manaview = value;
			if (!value)
			{
				MpEffectObject.SetActive(value: false);
				MpIconObject.SetActive(value: false);
				MP.gameObject.SetActive(value: false);
			}
		}
	}

	public void ChangeOver()
	{
		TrashAni.SetBool("Over", value: true);
	}

	public void ChangeExit()
	{
		TrashAni.SetBool("Over", value: false);
	}

	public void Start()
	{
		isNotSkillWindowParent = base.transform.parent.parent.tag != "SkillWindow";
	}

	public void Update()
	{
		if (Myskill == null)
		{
			return;
		}
		if (Myskill.NotCount)
		{
			MPIcon.sprite = QuickMP;
			if (!IsUseBig)
			{
				MPLight.sprite = QuickMP_Additive;
			}
			if (SaveManager.NowData.GameOptions.ColorBlindness)
			{
				MPIcon.sprite = QuickMP_ColorBlindness;
				if (!IsUseBig)
				{
					MPLight.sprite = QuickMP_ColorBlindness_Additive;
				}
			}
		}
		else
		{
			MPIcon.sprite = OriginMP;
			if (!IsUseBig)
			{
				MPLight.sprite = OriginMP_Additive;
			}
		}
		if (MainButton != null)
		{
			MainButton.Trashbutton.SetActive(!IsUseBig);
		}
		interactable = true;
		int aP_OverloadViewOnly = Myskill.AP_OverloadViewOnly;
		MP.text = aP_OverloadViewOnly.ToString();
		if (CharStatView)
		{
			TrashAni.SetBool("Trash", value: false);
		}
		if (BattleSystem.instance != null)
		{
			if (BattleSystem.instance.TargetSelecting)
			{
				if (BattleUseGlow != null)
				{
					BattleUseGlow.SetActive(value: false);
				}
			}
			else if (BattleUseGlow != null)
			{
				BattleUseGlow.SetActive(value: true);
			}
			CanWaste = true;
			for (int i = 0; i < Myskill.AllExtendeds.Count; i++)
			{
				if (!string.IsNullOrEmpty(Myskill.AllExtendeds[i].SkillParticleObject))
				{
					Myskill.AllExtendeds[i].SkillParticleAdd();
				}
				if (!Myskill.AllExtendeds[i].Terms() || !Myskill.AllExtendeds[i].ButtonSelectTerms())
				{
					interactable = false;
				}
			}
			if (Myskill.Master.MyTeam == BattleSystem.instance.AllyTeam && Myskill.Master.MyTeam.AP < aP_OverloadViewOnly)
			{
				interactable = false;
			}
			if (Myskill.Master.GetStat.Stun && !Myskill.CanUseStun)
			{
				interactable = false;
			}
			if (Myskill.NotAvailable)
			{
				interactable = false;
			}
			for (int j = 0; j < Myskill.AllExtendeds.Count; j++)
			{
				if (Myskill.AllExtendeds[j].SetAlwaysCanUse)
				{
					interactable = true;
					break;
				}
			}
			if (base.gameObject.activeSelf)
			{
				if (IsNowCasting)
				{
					Ani.SetBool("On", value: true);
				}
				else if (BattleSystem.instance.SelectedSkill == Myskill)
				{
					if (Myskill.BasicSkillButton == null && !IsUseBig)
					{
						MainAni.SetBool("Selected", value: true);
					}
				}
				else if (BattleSystem.instance.SelectedSkill == null)
				{
					if (Myskill.BasicSkillButton == null && !IsUseBig)
					{
						MainAni.SetBool("Selected", value: false);
					}
					if (interactable)
					{
						Ani.SetBool("On", value: true);
					}
				}
				else if (BattleSystem.instance.SelectedSkill != null && BattleSystem.instance.SelectedSkill != Myskill)
				{
					Ani.SetBool("On", value: false);
				}
			}
			if (Myskill.MyTeam.Skills.Find((Skill skill) => skill == Myskill) != null && Myskill.Master != null && Myskill.Master.IsDead)
			{
				Myskill.Except();
			}
			if (base.gameObject.activeSelf)
			{
				if (!IsNowCasting && !interactable)
				{
					Ani.SetBool("On", value: false);
				}
				else
				{
					Ani.SetBool("On", value: true);
				}
			}
			if (castskill != null && castskill.CastSpeed > 0)
			{
				CountingText.text = castskill.CastSpeed.ToString();
				Counting.gameObject.SetActive(value: true);
			}
			if (Myskill.NoExchange || Myskill.MyTeam.DiscardCount <= 0 || Myskill.BasicSkill)
			{
				CanWaste = false;
			}
			if (Myskill.IsWaste || Myskill.isExcept || Myskill.Master.GetStat.Stun)
			{
				TrashAni.SetBool("Trash", value: false);
			}
			else
			{
				TrashAni.SetBool("Trash", value: true);
			}
			for (int num = 0; num < Myskill.AllExtendeds.Count; num++)
			{
				Myskill.AllExtendeds[num].FixedUpdate();
			}
			for (int num2 = Myskill.AllExtendeds.Count - 1; num2 >= 0; num2--)
			{
				if (Myskill.AllExtendeds[num2].isDestroy)
				{
					Myskill.AllExtendeds.RemoveAt(num2);
				}
			}
		}
		if (!IsNowCasting)
		{
			for (int num3 = 0; num3 < Myskill.Master.Buffs.Count; num3++)
			{
				if (Myskill.Master.Buffs[num3].BuffIconScript != null && Myskill.Master.Buffs[num3].BuffIconScript.MyBuff != null && Myskill.Master.Buffs[num3].BuffData != null && !Myskill.Master.Buffs[num3].IsHide && Myskill.Master.Buffs[num3].SkillCautionView && !FindSkillBuffIcon(Myskill.Master.Buffs[num3]) && Myskill.Master.Buffs[num3].UseSkillBuff(Myskill) && !Myskill.BasicSkill)
				{
					SkillBuffList.Add(UnityEngine.Object.Instantiate(Myskill.Master.Buffs[num3].BuffIcon, SkillBuffCaution).GetComponent<BuffObject>());
					SkillBuffList[SkillBuffList.Count - 1].MyBuff = Myskill.Master.Buffs[num3].BuffIconScript.MyBuff;
					if (isNotSkillWindowParent && !CharStatView)
					{
						TrashAni.Play("TrashButton_AlignButton");
					}
				}
			}
			for (int num4 = 0; num4 < Myskill.AllExtendeds.Count; num4++)
			{
				Skill_Extended skill_Extended = Myskill.AllExtendeds[num4];
				if (skill_Extended.Data != null && !string.IsNullOrEmpty(skill_Extended.Data.IsIcon_Path) && !FindSkilBuffIcon(skill_Extended))
				{
					if (skill_Extended.BuffIcon == null)
					{
						skill_Extended.BuffIcon = AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_GUI_BuffIcon).Gameobject_Path, AddressableLoadManager.ManageType.None, SkillBuffCaution);
						SkillBuffList.Add(skill_Extended.BuffIcon.GetComponent<BuffObject>());
					}
					else
					{
						GameObject gameObject = AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_GUI_BuffIcon).Gameobject_Path, AddressableLoadManager.ManageType.None, SkillBuffCaution);
						SkillBuffList.Add(gameObject.GetComponent<BuffObject>());
					}
					SkillBuffList[SkillBuffList.Count - 1].SkillExtendedIcon(skill_Extended);
					if (isNotSkillWindowParent && !CharStatView)
					{
						TrashAni.Play("TrashButton_AlignButton");
					}
				}
			}
			for (int num5 = 0; num5 < SkillBuffList.Count; num5++)
			{
				if (SkillBuffList[num5].MyBuff != null && SkillBuffList[num5].MyBuff.BuffIcon == null)
				{
					UnityEngine.Object.Destroy(SkillBuffList[num5].gameObject);
					SkillBuffList.RemoveAt(num5);
					num5--;
				}
			}
		}
		else
		{
			CountingText.text = castskill.CastSpeed.ToString();
		}
	}

	public bool FindSkillBuffIcon(Buff buff)
	{
		foreach (BuffObject skillBuff in SkillBuffList)
		{
			if (buff == skillBuff.MyBuff)
			{
				return true;
			}
		}
		return false;
	}

	public bool FindSkilBuffIcon(Skill_Extended ex)
	{
		foreach (BuffObject skillBuff in SkillBuffList)
		{
			if (ex == skillBuff.SkillEx)
			{
				return true;
			}
		}
		return false;
	}

	public void InputData(Skill skill, CastingSkill Cast = null, bool IsUseMain = false)
	{
		skill.MyButton = this;
		BClickWaste = false;
		BeforeWaste = CanWaste;
		Myskill = skill;
		Name.text = skill.MySkill.Name;
		Name.color = Color.white;
		if (Myskill.Enforce)
		{
			Name.text += "+";
			Name.color = EnforceColor;
			Name.fontSharedMaterial = EnforceMaterial;
		}
		else if (Myskill.Enforce_Weak || Myskill.Enforce_CantUse)
		{
			Name.color = EnforceWeakColor;
		}
		if (PlayData.SpRuleCheck(typeof(SR_AllRandom)) && (PlayData.TSavedata.SpRule as SR_AllRandom).IsExistSkill(Myskill))
		{
			Name.text += "<sprite name=LockIcon>";
		}
		if (CharStatView)
		{
			SkillBuffCaution.gameObject.SetActive(value: false);
		}
		string text = CharacterSkinData.GetIllustChangePath(skill.Master.Info.KeyData, skill.MySkill.KeyID, 0);
		string text2 = CharacterSkinData.GetIllustChangePath(skill.Master.Info.KeyData, skill.MySkill.KeyID, 1);
		if (text.IsEmpty())
		{
			text = skill.Image_Skill;
		}
		else
		{
			IsChangedSkill = true;
		}
		if (text2.IsEmpty())
		{
			text2 = skill.Image_Button;
		}
		else
		{
			IsChangedSkill = true;
		}
		if (IsUseMain)
		{
			IsUseBig = IsUseMain;
			if (!string.IsNullOrEmpty(text))
			{
				AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Stage, SkillImage);
			}
			else
			{
				SkillImage.sprite = DefaultSkillSprite;
			}
			if (Myskill.MySkill.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
			{
				SkillTypeImage.gameObject.SetActive(value: false);
				ColorisGray = true;
			}
			if (Myskill.MySkill.Category.Key == GDEItemKeys.SkillCategory_DefultSkill)
			{
				SkillTypeImage.gameObject.SetActive(value: true);
				ColorisGray = true;
			}
			if (Myskill.MySkill.Rare || Myskill.MySkill.User == "Lucy")
			{
				SkillTypeImage.gameObject.SetActive(value: true);
				SkillTypeImage.sprite = RareSkill;
				ColorIsRed = true;
			}
			if (Myskill.TargetTypeKey == GDEItemKeys.s_targettype_all_enemy || Myskill.TargetTypeKey == GDEItemKeys.s_targettype_enemy || Myskill.TargetTypeKey == GDEItemKeys.s_targettype_enemy_PlusRandom || Myskill.TargetTypeKey == GDEItemKeys.s_targettype_random_enemy)
			{
				TargetImage.sprite = EnemyTargetSprite;
				TargetImage.color = Color.white;
			}
			TargetText.text = SkillToolTip.SkillTarget(Myskill.TargetTypeKey);
			if (TargetText.text == "")
			{
				TargetImage.gameObject.SetActive(value: false);
				FaceBackPos.anchoredPosition = new Vector2(-72.25f, 22f);
			}
		}
		else if (!string.IsNullOrEmpty(text2))
		{
			AddressableLoadManager.LoadAsyncAction(text2, AddressableLoadManager.ManageType.Stage, SkillImage);
		}
		else
		{
			SkillImage.sprite = DefaultSkillSprite_button;
		}
		CanWaste = true;
		if (Cast != null)
		{
			IsNowCasting = true;
			skill.IsNowCasting = true;
			castskill = Cast;
			if (skill.Counting > 0 || castskill.CastSpeed > 0)
			{
				CountingLeft = skill.Counting + BattleSystem.instance.AllyTeam.TurnActionNum;
				Counting.gameObject.SetActive(value: true);
			}
		}
		if (BattleUseGlow != null)
		{
			BattleUseGlow.SetActive(value: false);
		}
		if (BattleSystem.instance == null || CharStatView)
		{
			if (imagefade != null)
			{
				imagefade.ignoreParentGroups = false;
			}
		}
		else if (BattleSystem.instance.AllyTeam.Skills.Find((Skill s) => s == Myskill) != null && !IsUseMain && BattleUseGlow != null)
		{
			BattleUseGlow.SetActive(value: true);
		}
		if (skill.SkillExtendedImage == null)
		{
			foreach (Skill_Extended allExtended in skill.AllExtendeds)
			{
				if (allExtended.SpriteImage != null)
				{
					skill.SkillExtendedImage = allExtended.SpriteImage;
				}
			}
		}
		if (skill.SkillExtendedImage != null)
		{
			SEImage.sprite = skill.SkillExtendedImage;
			SEImage.SetNativeSize();
			SEImage.gameObject.SetActive(value: true);
			SEImage.GetComponent<Animator>().SetBool("On", value: true);
		}
		if (AutoDelete != null)
		{
			if (skill.AutoDelete >= 1)
			{
				AutoDelete.text = skill.AutoDelete.ToString();
				AutoDelete.transform.parent.gameObject.SetActive(value: true);
			}
			else
			{
				AutoDelete.transform.parent.gameObject.SetActive(value: false);
			}
			if (IsUseMain)
			{
				AutoDelete.transform.parent.gameObject.SetActive(value: false);
			}
		}
		CharData = skill.Master;
		if (_BeforeChardata == null || _BeforeChardata != CharData)
		{
			ChangeFace();
		}
		_BeforeChardata = CharData;
		if (skill.MySkill.Category.Key == GDEItemKeys.SkillCategory_PublicSkill && !Misc.NullCheck(FaceLine))
		{
			FaceLine.sprite = btn_public_line;
		}
		if (skill.MySkill.Category.Key == GDEItemKeys.SkillCategory_DefultSkill && !Misc.NullCheck(FaceLine))
		{
			FaceLine.sprite = btn_defult_line;
		}
		if ((skill.MySkill.Rare || skill.MySkill.User == "Lucy") && !Misc.NullCheck(FaceLine))
		{
			FaceLine.sprite = btn_Rare_line;
		}
		Update();
		if (base.gameObject.activeSelf)
		{
			if (!IsNowCasting && !interactable)
			{
				Ani.SetBool("On", value: false);
			}
			else
			{
				Ani.SetBool("On", value: true);
			}
		}
		if (BattleSystem.instance == null)
		{
			Canvas[] componentsInChildren = GetComponentsInChildren<Canvas>();
			for (int num = 0; num < componentsInChildren.Length; num++)
			{
				UnityEngine.Object.Destroy(componentsInChildren[num]);
			}
		}
	}

	public void ChangeFace()
	{
		dummy = false;
		ChildClear.Clear(Face.transform);
		if (Myskill.MySkill.Category.Key == GDEItemKeys.SkillCategory_LucySkill || (BattleSystem.instance != null && !Myskill.Master.NullCheck() && Myskill.Master.IsLucyNoC))
		{
			FaceObj.gameObject.SetActive(value: false);
			string text = "";
			if (IsUseBig)
			{
				text = CharacterSkinData.GetLucySkinData().Face_BigButton_Path;
				if (text.IsEmpty())
				{
					text = "Image/Character/SkillButton/Big/104 Lucy_Default";
				}
				Face_Big.gameObject.SetActive(value: true);
				AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Character, Face_Big);
			}
			else
			{
				text = CharacterSkinData.GetLucySkinData().Face_SmallButton_Path;
				if (text.IsEmpty())
				{
					text = "Image/Character/SkillButton/Small/58 Lucy_Default";
				}
				Face_Small.gameObject.SetActive(value: true);
				AddressableLoadManager.LoadAsyncAction(text, AddressableLoadManager.ManageType.Character, Face_Small);
			}
			dummy = true;
		}
		else if (BattleSystem.instance != null && Myskill.Master == BattleSystem.instance.DummyChar)
		{
			dummy = true;
		}
		else if (!Myskill.Master.Info.Ally)
		{
			if (!string.IsNullOrEmpty(Myskill.Master.Info.EnemyFace))
			{
				FaceObj.gameObject.SetActive(value: true);
				CharFace = AddressableLoadManager.Instantiate(Myskill.Master.Info.EnemyFace, AddressableLoadManager.ManageType.Stage, Face).GetComponent<Image>();
				CharFace.transform.localPosition = Vector3.zero;
				Face.localScale = new Vector3(0.3f, 0.3f, 0.3f);
			}
		}
		else if (Myskill.Master.Info.GetData != null)
		{
			string text2 = "";
			if (CharacterSkinData.SkinCheck(Myskill.Master.Info.GetData.Key))
			{
				text2 = ((!IsUseBig) ? CharacterSkinData.GetFace_SmallButton(Myskill.Master.Info.GetData) : CharacterSkinData.GetFace_BigButton(Myskill.Master.Info.GetData));
				if (text2.IsEmpty())
				{
					FaceObj.gameObject.SetActive(value: true);
					text2 = CharacterSkinData.GetFaceChar(Myskill.Master.Info.GetData, out var isFaceSmallEmpty);
					if (isFaceSmallEmpty)
					{
						Face.localScale = new Vector3(0.3f, 0.3f, 0.3f);
					}
					else
					{
						Face.localScale = new Vector3(0.7f, 0.7f, 0.7f);
					}
					CharFace = AddressableLoadManager.Instantiate(text2, AddressableLoadManager.ManageType.Stage, Face).GetComponent<Image>();
					CharFace.transform.localPosition = Vector3.zero;
				}
				else if (IsUseBig)
				{
					FaceObj.gameObject.SetActive(value: false);
					Face_Big.gameObject.SetActive(value: true);
					AddressableLoadManager.LoadAsyncAction(text2, AddressableLoadManager.ManageType.Character, Face_Big);
				}
				else
				{
					FaceObj.gameObject.SetActive(value: false);
					Face_Small.gameObject.SetActive(value: true);
					AddressableLoadManager.LoadAsyncAction(text2, AddressableLoadManager.ManageType.Character, Face_Small);
				}
			}
			else
			{
				if (IsUseBig)
				{
					text2 = Myskill.Master.Info.GetData.Face_BigButton_Path;
					if (SaveManager.NowData.GameOptions.DeleteGlasses && !Myskill.Master.Info.GetData.Face_BigButton_NG_Path.IsEmpty())
					{
						text2 = Myskill.Master.Info.GetData.Face_BigButton_NG_Path;
					}
				}
				else
				{
					text2 = Myskill.Master.Info.GetData.Face_SmallButton_Path;
					if (SaveManager.NowData.GameOptions.DeleteGlasses && !Myskill.Master.Info.GetData.Face_SmallButton_NG_Path.IsEmpty())
					{
						text2 = Myskill.Master.Info.GetData.Face_SmallButton_NG_Path;
					}
				}
				if (text2.IsEmpty())
				{
					FaceObj.gameObject.SetActive(value: true);
					if (!string.IsNullOrEmpty(Myskill.Master.Info.GetData.FaceSmallChar_Path))
					{
						text2 = Myskill.Master.Info.GetData.FaceSmallChar_Path;
						Face.localScale = new Vector3(0.7f, 0.7f, 0.7f);
					}
					else
					{
						text2 = Myskill.Master.Info.GetData.FaceOriginChar_Path;
						Face.localScale = new Vector3(0.3f, 0.3f, 0.3f);
					}
					CharFace = AddressableLoadManager.Instantiate(text2, AddressableLoadManager.ManageType.Character, Face).GetComponent<Image>();
					CharFace.transform.localPosition = Vector3.zero;
				}
				else if (IsUseBig)
				{
					FaceObj.gameObject.SetActive(value: false);
					Face_Big.gameObject.SetActive(value: true);
					AddressableLoadManager.LoadAsyncAction(text2, AddressableLoadManager.ManageType.Character, Face_Big);
				}
				else
				{
					FaceObj.gameObject.SetActive(value: false);
					Face_Small.gameObject.SetActive(value: true);
					AddressableLoadManager.LoadAsyncAction(text2, AddressableLoadManager.ManageType.Character, Face_Small);
				}
			}
		}
		if (IsUseBig)
		{
			FaceBackImg.enabled = FaceObj.activeSelf || Face_Big.gameObject.activeSelf;
		}
	}

	public void init()
	{
		base.transform.localScale = new Vector3(1f, 1f, 1f);
		Name.text = "";
		if (MP != null)
		{
			MP.text = "";
		}
		interactable = false;
		CharData = null;
	}

	public void CastingLineSet(bool On)
	{
		if (On && !(ShinyEffectObj != null))
		{
			ShinyEffectObj = UnityEngine.Object.Instantiate(ShinyEffectPrefab, ShinyEffectTr);
		}
	}

	public void OnPointerEnter()
	{
		if (IsUseBig)
		{
			base.transform.localScale = new Vector3(1.05f, 1.05f, 1.05f);
		}
		if (BattleSystem.instance != null && Myskill.Master.BattleInfo == null)
		{
			ToolTipWindow.SkillToolTip(base.transform, Myskill, CharData);
			return;
		}
		ToolTipWindow.SkillToolTip(TooltipTr, Myskill, CharData);
		if (Myskill.Master is BattleEnemy && IsNowCasting)
		{
			(Myskill.Master as BattleEnemy).CastingSkillMasterEffectOn();
		}
		if (BattleSystem.instance != null && CharData != null && Myskill.Master != BattleSystem.instance.DummyChar && Myskill.Master != BattleSystem.instance.AllyTeam.LucyAlly && CharData is BattleAlly)
		{
			(CharData as BattleAlly).WindowAni.SetTrigger("Selected");
		}
		if (BattleSystem.instance != null && !Myskill.BasicSkill && BattleSystem.instance.TargetSelecting && BattleSystem.instance.SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_skill && TargetSelects.OneSelect != null)
		{
			if (BattleSystem.instance.SkillTargetReturn(BattleSystem.instance.SelectedSkill, Myskill))
			{
				return;
			}
			TargetSelects.OneSelect.NewPos(TargetPos.position, Ally: true, this);
		}
		if (interactable && Myskill.AP >= 1 && BattleSystem.instance != null && !BattleSystem.instance.TargetSelecting && !UIManager.inst.CharstatUI.activeInHierarchy)
		{
			for (int num = Myskill.MyTeam.AP; num > Myskill.MyTeam.AP - Myskill.AP; num--)
			{
				BattleSystem.instance.ActWindow.APGroup.transform.GetChild(num - 1).GetComponent<Animator>().SetBool("Using", value: true);
			}
		}
		if (BattleSystem.instance != null && castskill != null)
		{
			if (BattleSystem.instance.ActWindow.On)
			{
				Myskill.Master.TargetLook();
			}
			BattleSystem.instance.CastTargetView(castskill);
			if (!castskill.Usestate.Info.Ally)
			{
				foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
				{
					if (enemy != castskill.Usestate)
					{
						enemy.UI.CharImage.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.33f);
					}
				}
			}
		}
		if (BattleSystem.instance != null && Myskill.Counting >= 1 && castskill == null && !BattleSystem.instance.TargetSelecting && BattleSystem.instance.ActWindow.On)
		{
			BattleSystem.instance.ActWindow.CountSkillPointEnter(Myskill);
		}
		if (!(BattleSystem.instance != null))
		{
			return;
		}
		foreach (Skill_Extended allExtended in Myskill.AllExtendeds)
		{
			allExtended.Special_SkillButtonPointerEnter();
		}
	}

	public void OnPointerExit()
	{
		if (IsUseBig)
		{
			base.transform.localScale = Vector3.one;
		}
		if (BattleSystem.instance != null)
		{
			if (!dummy && CharData is BattleAlly && (CharData as BattleAlly).WindowAni != null)
			{
				(CharData as BattleAlly).WindowAni.SetTrigger("Deselected");
			}
			if (castskill != null)
			{
				TargetSelects.Clear(Refresh: false);
				BattleSystem.instance.AllyList[0].TargetLook();
				foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
				{
					enemy.UI.CharImage.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f);
				}
			}
			if (!BattleSystem.instance.TargetSelecting)
			{
				Animator[] crystals = BattleSystem.instance.ActWindow.Crystals;
				for (int i = 0; i < crystals.Length; i++)
				{
					crystals[i].SetBool("Using", value: false);
				}
			}
			if (BattleSystem.instance != null && Myskill.Counting >= 1 && castskill == null && !BattleSystem.instance.TargetSelecting)
			{
				BattleSystem.instance.ActWindow.CountSkillPointExit();
			}
			if (Myskill.Master is BattleEnemy && IsNowCasting)
			{
				(Myskill.Master as BattleEnemy).CastingSkillMasterEffectOff();
			}
		}
		ToolTipWindow.ToolTipDestroy();
		if (!(BattleSystem.instance != null))
		{
			return;
		}
		foreach (Skill_Extended allExtended in Myskill.AllExtendeds)
		{
			allExtended.Special_SkillButtonPointerExit();
		}
	}

	public void ClickWaste()
	{
		if (CharStatView)
		{
			Click();
		}
		else if (BattleSystem.instance.AllyTeam.DiscardCount > 0)
		{
			BClickWaste = true;
			MainAni.Play("SkillButton_Waste");
			_Waste(use: false);
		}
	}

	public void UseWaste()
	{
		if (MainAni != null)
		{
			MainAni.Play("SkillButton_Waste");
		}
		_Waste(use: true);
	}

	public void HandFullWaste()
	{
		if (MainAni != null)
		{
			MainAni.Play("SkillButton_WasteByother");
		}
		_Waste(use: false, HandFullWaste: true);
	}

	public void Waste()
	{
		if (MainAni != null)
		{
			MainAni.Play("SkillButton_WasteByother");
		}
		_Waste(use: false);
	}

	public void Remove()
	{
		if (MainAni != null)
		{
			MainAni.Play("SkillButton_WasteByother");
		}
		UnityEngine.Object.Destroy(base.gameObject.transform.parent.gameObject);
	}

	public void WasteForce(bool use, bool HandFullWaste = false)
	{
		_Waste(use, HandFullWaste);
		if (MainAni != null)
		{
			MainAni.Play("Skillbutton_CutWaste");
		}
	}

	private void _Waste(bool use, bool HandFullWaste = false)
	{
		if (AlreadyWasted)
		{
			return;
		}
		AlreadyWasted = true;
		WasteButton.SetActive(value: false);
		base.transform.parent.tag = "Untagged";
		Myskill.DeleteData(use);
		if (!Myskill.Master.IsDead && !use)
		{
			if (BClickWaste)
			{
				Myskill.MyTeam.DiscardCount--;
				BClickWaste = false;
				if (!Myskill.IsWaste && !Myskill.isExcept && !Myskill.Master.GetStat.Stun)
				{
					BattleChar battleChar = null;
					bool flag = false;
					foreach (BattleAlly ally in BattleSystem.instance.AllyList)
					{
						if (ally.BuffFind(GDEItemKeys.Buff_B_Priest_9_T))
						{
							flag = true;
							if (ally.Info.KeyData == GDEItemKeys.Character_Priest)
							{
								battleChar = ally;
							}
							if (battleChar == null)
							{
								battleChar = ally;
							}
						}
					}
					if (flag)
					{
						if (battleChar != null)
						{
							BattleSystem.DelayInput(P_Priest._Oracle(battleChar, isClickDiscard: true));
						}
					}
					else
					{
						BattleTeam.DrawInput input = null;
						if (PlayData.Passive.Any((Item_Passive a) => a.itemkey == "WaterplayTube_SwimDLC"))
						{
							Item_Passive item = PlayData.Passive.Find((Item_Passive a) => a.itemkey == "WaterplayTube_SwimDLC");
							input = delegate(Skill s)
							{
								if (s.Master != null && !s.Master.Dummy && !s.Master.IsLucyNoC)
								{
									s.Master.BuffAdd("B_WaterplayTube", s.Master);
									(item.ItemScript as PassiveItemBase).ShinyEffect();
								}
							};
						}
						Myskill.MyTeam.Draw(input);
					}
				}
				foreach (Skill_Extended allExtended in Myskill.AllExtendeds)
				{
					allExtended.DiscardSingle(Click: true);
				}
				foreach (IP_Discard item2 in BattleSystem.instance.IReturn<IP_Discard>())
				{
					item2?.Discard(Click: true, Myskill, HandFullWaste);
				}
			}
			else
			{
				if (!HandFullWaste && !Myskill.isExcept)
				{
					foreach (Skill_Extended allExtended2 in Myskill.AllExtendeds)
					{
						if (allExtended2 is SkillExtedned_IlyaP)
						{
							BattleSystem.instance.IlyaWasteList.Add(allExtended2 as SkillExtedned_IlyaP);
						}
					}
				}
				foreach (Skill_Extended allExtended3 in Myskill.AllExtendeds)
				{
					allExtended3.DiscardSingle(Click: false);
				}
				foreach (IP_Discard item3 in BattleSystem.instance.IReturn<IP_Discard>())
				{
					item3?.Discard(Click: false, Myskill, HandFullWaste);
				}
			}
		}
		else
		{
			if (use)
			{
				foreach (Skill_Extended allExtended4 in Myskill.AllExtendeds)
				{
					allExtended4.UseWaste();
				}
			}
			if (!use)
			{
				BattleSystem.instance.AllyTeam.Draw(1);
			}
		}
		BattleSystem.instance.ActWindow.Window.GetSkillData(Myskill.MyTeam);
		BattleSystem.instance.ActWindow.WasteButton.WasteAfter();
	}

	public void WasteAfter()
	{
		UnityEngine.Object.Destroy(base.gameObject.transform.parent.gameObject);
	}

	public void RightMove()
	{
		int myNum = 0;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i].MyButton == this)
			{
				myNum = i;
				break;
			}
		}
		RightMoveNum(myNum, BlockInfinity: false);
	}

	public void RightMoveNum(int MyNum, bool BlockInfinity)
	{
		int num = 0;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i].MyButton == this)
			{
				num = i;
				break;
			}
		}
		MyNum++;
		if (MyNum >= BattleSystem.instance.AllyTeam.Skills.Count)
		{
			MyNum = 0;
		}
		if (BlockInfinity && num == MyNum)
		{
			BattleSystem.instance.AllyTeam.Skills[num].MyButton.OnPointerEnter();
		}
		else if (BattleSystem.instance.SkillTargetReturn(BattleSystem.instance.SelectedSkill, BattleSystem.instance.AllyTeam.Skills[MyNum]))
		{
			RightMoveNum(MyNum, BlockInfinity: true);
		}
		else
		{
			BattleSystem.instance.AllyTeam.Skills[MyNum].MyButton.OnPointerEnter();
		}
	}

	public void LeftMove()
	{
		int myNum = 0;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i].MyButton == this)
			{
				myNum = i;
				break;
			}
		}
		LeftMoveNum(myNum, BlockInfinity: false);
	}

	public void LeftMoveNum(int MyNum, bool BlockInfinity)
	{
		int num = 0;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i].MyButton == this)
			{
				num = i;
				break;
			}
		}
		MyNum--;
		if (MyNum < 0)
		{
			MyNum = BattleSystem.instance.AllyTeam.Skills.Count - 1;
		}
		if (BlockInfinity && num == MyNum)
		{
			BattleSystem.instance.AllyTeam.Skills[num].MyButton.OnPointerEnter();
		}
		else if (BattleSystem.instance.SkillTargetReturn(BattleSystem.instance.SelectedSkill, BattleSystem.instance.AllyTeam.Skills[MyNum]))
		{
			LeftMoveNum(MyNum, BlockInfinity: true);
		}
		else
		{
			BattleSystem.instance.AllyTeam.Skills[MyNum].MyButton.OnPointerEnter();
		}
	}

	public void Click()
	{
		if (ClickDelegate != null && ClickDelegate.GetInvocationList().GetLength(0) != 0)
		{
			bool flag = true;
			foreach (Skill_Extended allExtended in Myskill.AllExtendeds)
			{
				if (!allExtended.ButtonSelectTerms())
				{
					flag = false;
				}
			}
			if (!flag)
			{
				return;
			}
			MasterAudio.PlaySound("CardPick");
			try
			{
				ClickDelegate(this);
				if (BattleSystem.instance != null)
				{
					foreach (Skill_Extended allExtended2 in Myskill.AllExtendeds)
					{
						allExtended2.Special_SkillButtonPointerClick();
					}
				}
			}
			catch
			{
			}
			SelectSkillList.ButtonList.Clear();
		}
		else
		{
			if (Myskill.Master.Dummy || IsNowCasting || (isBattleMainSkills && (BattleSystem.instance.DelayWait || !BattleSystem.instance.ActWindow.On)))
			{
				return;
			}
			bool flag2 = true;
			if (BattleSystem.instance != null)
			{
				if (UIManager.inst.CharstatUI.activeInHierarchy)
				{
					return;
				}
				if (BattleSystem.instance.TargetSelecting && Myskill == BattleSystem.instance.SelectedSkill)
				{
					ChildClear.Clear(BattleSystem.instance.ActWindow.ItemSkillView);
					BattleSystem.instance.TargetSelectCancel();
				}
				else if (BattleSystem.instance.TargetSelecting && !Myskill.BasicSkill && BattleSystem.instance.SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_allskill)
				{
					BattleSystem.instance.SkillTargetAdd(Myskill);
				}
				else if (BattleSystem.instance.TargetSelecting && !Myskill.BasicSkill && BattleSystem.instance.SelectedSkill.TargetTypeKey == GDEItemKeys.s_targettype_skill)
				{
					if (BattleSystem.instance.SkillTargetReturn(BattleSystem.instance.SelectedSkill, Myskill))
					{
						return;
					}
					BattleSystem.instance.SkillTargetAdd(Myskill);
				}
				else if (interactable)
				{
					if (!BattleSystem.instance.TargetSelecting)
					{
						if (GamepadManager.IsPad)
						{
							BattleSystem.instance.skillIndex = GamepadManager.GetTargetIndex();
						}
						if (Myskill.TargetTypeKey == GDEItemKeys.s_targettype_Misc || Myskill.TargetTypeKey == GDEItemKeys.s_targettype_allskill)
						{
							BattleSystem.instance.SelectedSkill = Myskill;
							BattleSystem.instance.ActionAlly = Myskill.Master as BattleAlly;
							BattleSystem.instance.SkillTargetAdd(Myskill);
						}
						else if (Myskill.TargetTypeKey == GDEItemKeys.s_targettype_choiceskill)
						{
							BattleSystem.instance.TargetSelecting = true;
							BattleSystem.instance.SelectedSkill = Myskill;
							BattleSystem.instance.ActionAlly = Myskill.Master as BattleAlly;
							List<Skill> choiceSkillList = Myskill.ChoiceSkillList;
							foreach (Skill item in choiceSkillList)
							{
								item.CloneOther_AllExtendeds(Myskill);
							}
							BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(choiceSkillList, ChoiceSkill, ScriptLocalization.System_SkillSelect.EffectSelect, back: true, ManaView: false));
						}
						else
						{
							Myskill.Master.BattleInfo.TargetSelect(Myskill, Myskill.Master);
						}
					}
				}
				else
				{
					flag2 = false;
				}
			}
			if (flag2)
			{
				GetComponent<EventSounds>().ReceiveEvent("SkillSelected", Vector3.zero);
			}
		}
	}

	public void PadClick()
	{
		if (GamepadManager.IsPad)
		{
			Click();
		}
	}

	public static void ChoiceSkill(SkillButton Mybutton)
	{
		Skill skill = new Skill();
		skill = Mybutton.Myskill.CloneSkill(Perfect: true, null, null, NewCharinfo: true);
		ChildClear.Clear(BattleSystem.instance.ActWindow.ItemSkillView);
		GameObject obj = ToolTipWindow.SkillToolTip(BattleSystem.instance.ActWindow.ItemSkillView, skill, skill.Master);
		obj.transform.SetParent(BattleSystem.instance.ActWindow.ItemSkillView);
		obj.transform.Find("PlusTooltip").gameObject.SetActive(value: false);
		obj.GetComponent<SkillToolTip>().LayerDown();
		if (BattleSystem.instance.SelectedSkill.NotCount)
		{
			skill.NotCount = true;
		}
		skill.OriginalSelectSkill = BattleSystem.instance.SelectedSkill;
		BattleSystem.instance.ActionAlly = Mybutton.Myskill.Master as BattleAlly;
		ToolTipWindow.ToolTip = null;
		BattleSystem.instance.ItemSelect = true;
		BattleSystem.instance.TargetSelect(skill, skill.Master);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		OnPointerEnter();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		OnPointerExit();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			Click();
		}
	}

	public void SkillCutCapture()
	{
		StartCoroutine(CaptureObject.Capture(CaptureImageLeft, CaptureImageRight));
	}

	public void SkillCutEffectOut()
	{
		CaptureObject.CutActive(CaptureImageLeft, CaptureImageRight);
	}
}
