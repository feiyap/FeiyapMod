using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnforceButton : MonoBehaviour
{
	public TextMeshProUGUI Title;

	public TextMeshProUGUI Main;

	public TextMeshProUGUI ConditionalTitle;

	public TextMeshProUGUI Conditional;

	public Skill_Extended MainExtended;

	public UI_Enforce MainUI;

	public UI_EnforceComplete EnforceComplete;

	public bool Weak;

	public BattleChar SelectChar;

	public Image MainImage;

	public Image BoxImage;

	public Sprite WeakNormalSprite;

	public Sprite WeakOverSprite;

	public Sprite WeakBoxSprite;

	public Sprite WeakBoxOverSprite;

	public Sprite EnforceNormalSprite;

	public Sprite EnforceOverSprite;

	public Sprite EnforceBoxSprite;

	public Sprite EnforceBoxOverSprite;

	public GameObject SkillFace;

	public TextMeshProUGUI Face_Name;

	public Transform Face_Center;

	public Skill IsSkillFirst;

	public Character IsCharOnly;

	private void Start()
	{
		Main.text = MainExtended.Data.Name;
		Title.text = ScriptLocalization.UI_Enforce.Enforce;
		if (Weak)
		{
			Conditional.gameObject.SetActive(value: false);
			Title.color = new Color(0.63f, 0f, 0.1f);
			Title.text = ScriptLocalization.UI_Enforce.Weak;
			Main.color = new Color(0.63f, 0f, 0.1f);
			ConditionalTitle.color = new Color(0.63f, 0f, 0.1f);
			Conditional.color = new Color(0.63f, 0f, 0.1f);
			MainImage.sprite = WeakNormalSprite;
			BoxImage.sprite = WeakBoxSprite;
		}
		Conditional.text = MainExtended.Data.EnforceString;
		if (Conditional.text == "")
		{
			Conditional.gameObject.SetActive(value: false);
			ConditionalTitle.gameObject.SetActive(value: false);
		}
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character, out dataKeys);
		List<GDECharacterData> list = new List<GDECharacterData>();
		foreach (string item2 in dataKeys)
		{
			GDECharacterData item = new GDECharacterData(item2);
			list.Add(item);
		}
		if (MainExtended.Data.NeedCharacter == null || !(MainExtended.Data.NeedCharacter != ""))
		{
			return;
		}
		foreach (GDECharacterData item3 in list)
		{
			if (!(item3.Key == MainExtended.Data.NeedCharacter))
			{
				continue;
			}
			GetComponent<SimpleTooltip>().enabled = true;
			SkillFace.SetActive(value: true);
			string enforceTooltip = ScriptLocalization.UI_Enforce.EnforceTooltip;
			GetComponent<SimpleTooltip>().TooltipString = enforceTooltip.Replace("&a", item3.name);
			string text = "";
			if (CharacterSkinData.SkinCheck(item3.Key))
			{
				text = CharacterSkinData.GetFaceChar(item3, out var isFaceSmallEmpty);
				if (isFaceSmallEmpty)
				{
					Face_Center.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
				}
			}
			else
			{
				text = (item3.FaceSmallChar_Path.IsEmpty() ? item3.FaceOriginChar_Path : item3.FaceSmallChar_Path);
				if (item3.FaceSmallChar_Path.IsEmpty())
				{
					Face_Center.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
				}
			}
			AddressableLoadManager.Instantiate(text, AddressableLoadManager.ManageType.Stage, Face_Center);
			enforceTooltip = ScriptLocalization.UI_Enforce.FaceName;
			Face_Name.text = enforceTooltip.Replace("&a", item3.name);
			break;
		}
	}

	private void Update()
	{
	}

	public void Select()
	{
		if (IsCharOnly != null)
		{
			List<Skill> list = new List<Skill>();
			foreach (Skill skill in IsCharOnly.GetBattleChar.Skills)
			{
				if (!skill.Enforce && !skill.Enforce_CantUse && !skill.Enforce_Weak && skill.MySkill.Category.Key != GDEItemKeys.SkillCategory_DefultSkill && MainExtended.CanSkillEnforce(skill) && MainExtended.CanSkillEnforceChar(skill))
				{
					list.Add(skill);
				}
			}
			SelectSkillList.NewSelectSkillList(back: true, Main.text, list, SkillEnforceButton, ManaView: true, HideButtonView: false, IsShowMySkill: true);
			return;
		}
		if (IsSkillFirst == null)
		{
			List<Skill> list2 = new List<Skill>();
			foreach (Character item in PlayData.TSavedata.Party)
			{
				if (SelectChar != null && SelectChar.Info != item)
				{
					continue;
				}
				foreach (Skill skill2 in item.GetBattleChar.Skills)
				{
					if (!skill2.Enforce && !skill2.Enforce_CantUse && !skill2.Enforce_Weak && skill2.MySkill.Category.Key != GDEItemKeys.SkillCategory_DefultSkill && MainExtended.CanSkillEnforce(skill2) && MainExtended.CanSkillEnforceChar(skill2))
					{
						list2.Add(skill2);
					}
				}
			}
			SelectSkillList.NewSelectSkillList(back: true, Main.text, list2, SkillEnforceButton, ManaView: true, HideButtonView: false, IsShowMySkill: true);
			return;
		}
		foreach (CharInfoSkillData skillData in IsSkillFirst.Master.Info.SkillDatas)
		{
			if (skillData == IsSkillFirst.CharinfoSkilldata)
			{
				bool isLock = false;
				if (PlayData.SpRuleCheck(typeof(SR_AllRandom)) && (PlayData.TSavedata.SpRule as SR_AllRandom).IsExistSkill(skillData))
				{
					(PlayData.TSavedata.SpRule as SR_AllRandom).SkillRemove(skillData);
					isLock = true;
				}
				skillData.SKillExtended = MainExtended;
				MainUI.SelfDestroy();
				if (!Weak)
				{
					UI_EnforceComplete component = UIManager.InstantiateActive(EnforceComplete.gameObject).GetComponent<UI_EnforceComplete>();
					component.Init(IsSkillFirst, skillData.SKillExtended.Data.Name, isLock);
					component.camp = MainUI.MainCamp;
				}
				break;
			}
		}
		GamepadManager.Remove(MainUI.layout);
	}

	public void SkillEnforceButton(SkillButton Mybutton)
	{
		foreach (CharInfoSkillData skillData in Mybutton.Myskill.Master.Info.SkillDatas)
		{
			if (Mybutton.Myskill.CharinfoSkilldata != null && skillData == Mybutton.Myskill.CharinfoSkilldata)
			{
				bool isLock = false;
				if (PlayData.SpRuleCheck(typeof(SR_AllRandom)) && (PlayData.TSavedata.SpRule as SR_AllRandom).IsExistSkill(skillData))
				{
					(PlayData.TSavedata.SpRule as SR_AllRandom).SkillRemove(skillData);
					isLock = true;
				}
				skillData.SKillExtended = MainExtended;
				MainUI.SelfDestroy();
				if (!Weak)
				{
					MasterAudio.PlaySound("Enforce");
					UI_EnforceComplete component = UIManager.InstantiateActive(EnforceComplete.gameObject).GetComponent<UI_EnforceComplete>();
					component.Init(Mybutton.Myskill, skillData.SKillExtended.Data.Name, isLock);
					component.camp = MainUI.MainCamp;
				}
				break;
			}
		}
		GamepadManager.Remove(MainUI.layout);
	}

	public void OnPointerEnter()
	{
		if (Weak)
		{
			Title.color = Color.red;
			Main.color = Color.red;
			ConditionalTitle.color = Color.red;
			Conditional.color = Color.red;
			MainImage.sprite = WeakOverSprite;
			BoxImage.sprite = WeakBoxOverSprite;
			GetComponent<RectTransform>().localScale = new Vector3(1.06f, 1.06f, 1.06f);
		}
		else
		{
			Title.color = Color.white;
			Main.color = Color.white;
			ConditionalTitle.color = Color.white;
			Conditional.color = Color.white;
			MainImage.sprite = EnforceOverSprite;
			BoxImage.sprite = EnforceBoxOverSprite;
			GetComponent<RectTransform>().localScale = new Vector3(1.06f, 1.06f, 1.06f);
		}
	}

	public void OnPointerExit()
	{
		if (Weak)
		{
			Title.color = new Color(0.63f, 0f, 0.1f);
			Main.color = new Color(0.63f, 0f, 0.1f);
			ConditionalTitle.color = new Color(0.63f, 0f, 0.1f);
			Conditional.color = new Color(0.63f, 0f, 0.1f);
			MainImage.sprite = WeakNormalSprite;
			BoxImage.sprite = WeakBoxSprite;
			GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			Title.color = new Color(0.6f, 0.6f, 0.6f);
			Main.color = new Color(0.6f, 0.6f, 0.6f);
			ConditionalTitle.color = new Color(0.6f, 0.6f, 0.6f);
			Conditional.color = new Color(0.6f, 0.6f, 0.6f);
			MainImage.sprite = EnforceNormalSprite;
			BoxImage.sprite = EnforceBoxSprite;
			GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		}
	}

	public void OnPointerClick()
	{
		if (Weak)
		{
			Title.color = Color.red;
			Main.color = Color.red;
			ConditionalTitle.color = Color.red;
			Conditional.color = Color.red;
			MainImage.sprite = WeakOverSprite;
			BoxImage.sprite = WeakBoxSprite;
			GetComponent<RectTransform>().localScale = new Vector3(1.06f, 1.06f, 1.06f);
		}
		else
		{
			Title.color = Color.white;
			Main.color = Color.white;
			ConditionalTitle.color = Color.white;
			Conditional.color = Color.white;
			MainImage.sprite = EnforceOverSprite;
			BoxImage.sprite = EnforceBoxSprite;
			GetComponent<RectTransform>().localScale = new Vector3(1.06f, 1.06f, 1.06f);
		}
		Select();
	}
}
