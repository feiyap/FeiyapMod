using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CharFace : MonoBehaviour, IDropHandler, IEventSystemHandler
{
	public Transform FaceAlign;

	public TextMeshProUGUI LevelText;

	public Image HpBar;

	public GameObject OverLine;

	public BattleAlly AllyCharacter;

	public int MaxHP;

	public int Hp;

	public int Level;

	public CharEquipInven Equip;

	[SerializeField]
	private CharStatV4 Main;

	public int Index;

	public bool IsLucy;

	public Image LucyImage;

	public GameObject TooltipObj;

	public GameObject LevelUpAlarmObj;

	private void OnEnable()
	{
		if (IsLucy)
		{
			string faceOriginChar_Path = CharacterSkinData.GetLucySkinData().FaceOriginChar_Path;
			ChildClear.Clear(FaceAlign);
			AddressableLoadManager.Instantiate(faceOriginChar_Path, AddressableLoadManager.ManageType.Stage, FaceAlign);
		}
	}

	public void InputData(BattleAlly CInfo, CharStatV4 ch, int num)
	{
		AllyCharacter = CInfo;
		Main = ch;
		Index = num + 1;
		ChildClear.Clear(FaceAlign);
		string text = "";
		if (CharacterSkinData.SkinCheck(CInfo.Info.GetData.Key))
		{
			text = CharacterSkinData.GetFaceChar(CInfo.Info.GetData, out var isFaceSmallEmpty);
			if (isFaceSmallEmpty)
			{
				FaceAlign.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
			}
		}
		else
		{
			text = (CInfo.Info.GetData.FaceSmallChar_Path.IsEmpty() ? CInfo.Info.GetData.FaceOriginChar_Path : CInfo.Info.GetData.FaceSmallChar_Path);
			if (CInfo.Info.GetData.FaceSmallChar_Path.IsEmpty())
			{
				FaceAlign.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
			}
		}
		AddressableLoadManager.Instantiate(text, AddressableLoadManager.ManageType.Stage, FaceAlign);
		Equip.Info = AllyCharacter.Info;
		Equip.CreateInven(2);
	}

	public void Init()
	{
		ToolTipWindow.ToolTipDestroy();
		Main.RemovePassive();
		Main.NowCharIndex = Index - 1;
		Main.FaceNum = Index;
		Main.Name.text = AllyCharacter.Info.Name;
		Main.PPreview.Info = AllyCharacter.Info;
		Main.LevelUpBtn.onClick.RemoveAllListeners();
		Main.LevelUpBtn.onClick.AddListener(delegate
		{
			Upgrade();
		});
		if (AllyCharacter.Info.GetData.PassiveUnlockLV1 || AllyCharacter.Info.LV > 1)
		{
			Main.PPreview.enabled = true;
		}
		foreach (CharFace faceInfo in Main.FaceInfos)
		{
			faceInfo.OverLine.SetActive(value: false);
		}
		OverLine.SetActive(value: true);
		if (AllyCharacter.Info.GetData.Role.Key == GDEItemKeys.CharRole_Role_DPS)
		{
			Main.RoleImage.sprite = Main.Role_ATK;
			Main.RoleText.text = ScriptLocalization.System_Character_Role.Deal;
		}
		if (AllyCharacter.Info.GetData.Role.Key == GDEItemKeys.CharRole_Role_Tank)
		{
			Main.RoleImage.sprite = Main.Role_DEF;
			Main.RoleText.text = ScriptLocalization.System_Character_Role.Tank;
		}
		if (AllyCharacter.Info.GetData.Role.Key == GDEItemKeys.CharRole_Role_Support)
		{
			Main.RoleImage.sprite = Main.Role_SUP;
			Main.RoleText.text = ScriptLocalization.System_Character_Role.Sup;
		}
		AllyCharacter.Skills = Skill.CharToSkills(AllyCharacter, PlayData.TempBattleTeam);
		CharEquipInven equip = Main.Equip;
		equip.SlotClear();
		equip.Info = AllyCharacter.Info;
		equip.CreateInven(AllyCharacter.Info.Equip);
		equip.Equip = true;
		Statistics_Character charData = SaveManager.NowData.statistics.GetCharData(AllyCharacter.Info.GetData.Key);
		if (AllyCharacter.Info.GetData.Key == GDEItemKeys.Character_Phoenix)
		{
			Main.FriendShipObj.SetActive(value: true);
			Main.FriendShipLine.SetActive(value: false);
		}
		else if (!Misc.IsOriginPlaybleChar(AllyCharacter.Info.GetData.Key))
		{
			Main.FriendShipObj.SetActive(value: true);
			Main.FriendShipLine.SetActive(charData.FriendshipLV < 4 && charData.IsCrimsonDialogue);
		}
		else
		{
			Main.FriendShipObj.SetActive(AllyCharacter.Info.GetData.CanFriendShip);
			Main.FriendShipLine.SetActive(charData.FriendshipLV < 4 && charData.IsCrimsonDialogue && AllyCharacter.Info.GetData.CanFriendShip);
		}
		foreach (GameObject item in Main.FriendShipIcon)
		{
			item.SetActive(value: false);
		}
		for (int num = 0; num < charData.FriendshipLV; num++)
		{
			Main.FriendShipIcon[num].SetActive(value: true);
		}
		if (BattleSystem.instance != null)
		{
			equip.ItemView = true;
		}
		else
		{
			equip.ItemView = false;
		}
		equip.ItemUpdateFromInven();
		ChildClear.Clear(Main.CharacterFace.transform);
		string text = "";
		text = ((!CharacterSkinData.SkinCheck(AllyCharacter.Info.GetData.Key)) ? AllyCharacter.Info.GetData.BattleChar_Path : CharacterSkinData.GetBattleChar(AllyCharacter.Info.GetData));
		AddressableLoadManager.Instantiate(text, AddressableLoadManager.ManageType.Stage, Main.CharacterFace.transform);
		ChildClear.Clear(Main.CharSkillAlign);
		List<GameObject> list = new List<GameObject>();
		foreach (Skill skill2 in AllyCharacter.Skills)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Main.SkillBtn, Main.CharSkillAlign);
			gameObject.GetComponent<SkillButtonMain>().Skillbutton.CharStatView = true;
			gameObject.GetComponent<SkillButtonMain>().Skillbutton.InputData(skill2);
			if (gameObject.GetComponent<SkillButtonMain>().Skillbutton.GetComponent<ScrollEvent>() == null)
			{
				gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.AddComponent<ScrollEvent>();
				gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.GetComponent<ScrollEvent>().SR = Main.CharSkillScroll;
			}
			EventTrigger.Entry entry = new EventTrigger.Entry();
			entry.eventID = EventTriggerType.PointerEnter;
			entry.callback.AddListener(delegate
			{
				Main.SetIsSkillMouseOn(b: true);
			});
			EventTrigger.Entry entry2 = new EventTrigger.Entry();
			entry2.eventID = EventTriggerType.PointerExit;
			entry2.callback.AddListener(delegate
			{
				Main.SetIsSkillMouseOn(b: false);
			});
			gameObject.GetComponent<SkillButtonMain>().Skillbutton.GetComponent<EventTrigger>().triggers.Add(entry);
			gameObject.GetComponent<SkillButtonMain>().Skillbutton.GetComponent<EventTrigger>().triggers.Add(entry2);
			list.Add(gameObject);
		}
		Main.PSV.MainList = list.Cast<object>().ToList();
		if (!string.IsNullOrEmpty(AllyCharacter.Info.GetData.PassiveIcon_Path))
		{
			AddressableLoadManager.LoadAsyncAction(AllyCharacter.Info.GetData.PassiveIcon_Path, AddressableLoadManager.ManageType.Stage, Main.PassiveImage);
		}
		Main.PassiveNameText.text = AllyCharacter.Info.GetData.PassiveName;
		ChildClear.Clear(Main.FixedSkillAlign);
		GameObject gameObject2 = UnityEngine.Object.Instantiate(Main.SkillBtn, Main.FixedSkillAlign);
		Skill skill = AllyCharacter.Info.BasicSkill.CreateSkill(AllyCharacter, PlayData.TempBattleTeam);
		gameObject2.GetComponent<SkillButtonMain>().Skillbutton.InputData(skill);
		gameObject2.GetComponent<SkillButtonMain>().Skillbutton.Myskill.BasicSkill = true;
		GDESkillData gDESkillData = new GDESkillData(skill.MySkill.KeyID);
		string text2 = CharacterSkinData.GetIllustChangePath(AllyCharacter.Info.KeyData, gDESkillData.KeyID, 1);
		if (text2.IsEmpty())
		{
			text2 = gDESkillData.Image_1_Path;
		}
		AddressableLoadManager.LoadAsyncAction(text2, AddressableLoadManager.ManageType.Stage, gameObject2.GetComponent<SkillButtonMain>().Skillbutton.SkillImage);
		Main.ParamSkillNum.SetParameterValue("SkillNum", AllyCharacter.Skills.Count.ToString());
		if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule is SR_Solo)
		{
			Equip.GetComponent<CanvasGroup>().alpha = 0f;
		}
		else
		{
			foreach (CharFace charInfo in Main.CharInfos)
			{
				charInfo.Equip.GetComponent<CanvasGroup>().alpha = 1f;
			}
		}
		if (GamepadManager.IsPad)
		{
			UIManager.inst.StartCoroutine(Main.Co_ChangeLayout(Main.CharacterLayouts["LevelupLayout"], IndexChange: true));
		}
	}

	public void UpdateEquip()
	{
		if (IsLucy || !Equip.gameObject.activeSelf || AllyCharacter == null || Equip.InventoryItems == null)
		{
			return;
		}
		Equip.CreateInven(AllyCharacter.Info.Equip);
		for (int i = 0; i < Equip.Align.transform.childCount; i++)
		{
			Equip.Align.transform.GetChild(i).GetComponent<ItemSlot>().DisableObj.GetComponent<RectTransform>().sizeDelta = new Vector2(41f, 41f);
			if (!Equip.Align.transform.Find("TooltipObj"))
			{
				GameObject obj = UnityEngine.Object.Instantiate(TooltipObj, Equip.Align.transform.GetChild(i));
				obj.name = "TooltipObj";
				obj.transform.localPosition = Vector3.zero;
				obj.SetActive(value: true);
			}
		}
		Equip.ItemUpdateFromInven();
		if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule is SR_Solo)
		{
			Equip.GetComponent<CanvasGroup>().alpha = 0f;
		}
		else
		{
			Equip.GetComponent<CanvasGroup>().alpha = 1f;
		}
	}

	public void Click()
	{
		if (Main == null)
		{
			return;
		}
		if (ItemObject.itemBeingDragged != null && ItemObject.itemBeingDragged.DragItemData != null)
		{
			ItemObject.itemBeingDragged.DragItemData.enddrag(Leftbutton: true);
		}
		if (GamepadManager.IsPad && GamepadManager.ItemMoveOn)
		{
			GamepadManager.inst.ItemActReset();
			Main.UpdateCharEquip();
		}
		if (IsLucy)
		{
			if (Main.NowSelectNum == 0)
			{
				return;
			}
			foreach (CharFace faceInfo in Main.FaceInfos)
			{
				faceInfo.OverLine.SetActive(value: false);
			}
			OverLine.SetActive(value: true);
			Main.OpenPage(0);
		}
		else
		{
			if (Main.NowSelectNum == 0)
			{
				Main.OpenPage(1);
			}
			Init();
		}
	}

	public void Over()
	{
		base.transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
	}

	public void Exit()
	{
		base.transform.localScale = Vector3.one;
	}

	private void Update()
	{
		if (IsLucy)
		{
			return;
		}
		Hp = AllyCharacter.Info.Hp;
		MaxHP = AllyCharacter.GetStat.maxhp;
		HpBar.fillAmount = (float)Hp / (float)MaxHP;
		Level = AllyCharacter.Info.LV;
		if (Level >= Character.MAXLV)
		{
			LevelText.text = "LV.MAX";
		}
		else
		{
			LevelText.text = "LV." + Level;
		}
		if (Index - 1 == Main.NowCharIndex)
		{
			Main.HpBar.fillAmount = (float)Hp / (float)MaxHP;
			Main.Hp.text = Hp + "/" + MaxHP;
			if (Level >= Character.MAXLV)
			{
				Main.LevelText.text = "Lv.MAX";
				Main.LevelSoulNum.gameObject.SetActive(value: false);
			}
			else
			{
				Main.LevelText.text = "Lv " + Level;
				Main.LevelSoulNum.text = AllyCharacter.Info.UpgradeStoneNum.ToString();
				Main.LevelSoulNum.gameObject.SetActive(value: true);
			}
			if (AllyCharacter.Info.UpgradeStoneNum <= PlayData.Soul && BattleSystem.instance == null && Level < Character.MAXLV)
			{
				Main.LevelUpBtn.interactable = true;
			}
			else
			{
				Main.LevelUpBtn.interactable = false;
			}
			Stat stat = new Stat();
			if (Main.LevelupOn)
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
				Main.Hp.text = stringBuilder2.ToString();
			}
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
			Main.StatNum.text = stringBuilder3.ToString();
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
			Main.ResistText.text = stringBuilder4.ToString();
			Main.SuccessText.text = stringBuilder5.ToString();
		}
	}

	public void SetLevelUpAlarm(bool b)
	{
		LevelUpAlarmObj.SetActive(b);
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

	private void Upgrade()
	{
		Upgrade(false);
	}

	public void Upgrade(bool free = false)
	{
		if (Level >= Character.MAXLV || (!free && AllyCharacter.Info.UpgradeStoneNum > PlayData.Soul) || !(BattleSystem.instance == null))
		{
			return;
		}
		if (!free)
		{
			PlayData.Soul -= AllyCharacter.Info.UpgradeStoneNum;
		}
		MasterAudio.PlaySound("SE_ClickButton");
		if (!free)
		{
			AllyCharacter.Info.InputSoul += AllyCharacter.Info.UpgradeStoneNum;
		}
		new List<Skill>();
		SkillButton.SkillClickDel skillClickDel = SkillAdd;
		LevelUp();
		if (AllyCharacter.Info.LV > 2 && SaveManager.NowData.statistics.GetCharData(AllyCharacter.Info.KeyData).IsPlusSkill)
		{
			SaveManager.NowData.statistics.GetCharData(AllyCharacter.Info.KeyData).IsPlusSkill = false;
			List<Skill> list = new List<Skill>();
			list.AddRange(GetRandomSkill(5));
			if (list.Count >= 4)
			{
				list[3].ExtendedAdd(GDEItemKeys.SkillExtended_FriendShip_Ex);
			}
			if (list.Count >= 5)
			{
				list[4].ExtendedAdd(GDEItemKeys.SkillExtended_FriendShip_Ex);
			}
			FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, skillClickDel, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: true, ShowMySkillBtn: true, ShowFace: false));
		}
		else if (AllyCharacter.Info.LV == 2 && SaveManager.NowData.statistics.GetCharData(AllyCharacter.Info.KeyData).FriendshipLV >= 3)
		{
			List<Skill> list2 = new List<Skill>();
			list2.AddRange(GetRandomSkill(5));
			if (list2.Count >= 4)
			{
				list2[3].ExtendedAdd(GDEItemKeys.SkillExtended_FriendShip_Ex);
			}
			if (list2.Count >= 5)
			{
				list2[4].ExtendedAdd(GDEItemKeys.SkillExtended_FriendShip_Ex);
			}
			FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list2, skillClickDel, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: true, ShowMySkillBtn: true, ShowFace: false));
		}
		else
		{
			FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(GetRandomSkill(), skillClickDel, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: true, ShowMySkillBtn: true, ShowFace: false));
		}
		if (SaveManager.Difficalty == 2 && AllyCharacter.Info.LV == 2)
		{
			FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(GetRandomSkill(), skillClickDel, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: true, ShowMySkillBtn: true, ShowFace: false));
		}
		if (AllyCharacter.Info.Passive != null && AllyCharacter.Info.Passive is IP_LevelUp iP_LevelUp)
		{
			iP_LevelUp.LevelUp();
		}
		List<IP_LevelUp> list3 = new List<IP_LevelUp>();
		foreach (Item_Passive item in PlayData.Passive)
		{
			if (item.ItemScript.OnePassive)
			{
				list3.Add(item.ItemScript as IP_LevelUp);
			}
		}
		if (PlayData.TSavedata.SpRule != null)
		{
			list3.Add(PlayData.TSavedata.SpRule as IP_LevelUp);
		}
		foreach (IP_LevelUp item2 in list3)
		{
			item2?.LevelUp();
		}
	}

	public IEnumerator Co_LevelUp()
	{
		yield return new WaitForSeconds(0.1f);
		LevelUp();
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
		if (GamepadManager.IsPad)
		{
			GamepadManager.SetPrev(Main.CharacterLayouts["LevelupLayout"]);
		}
		AllyCharacter.Info.UseSoulStone(Mybutton.Myskill);
		Init();
		Main.ParamSkillNum.SetParameterValue("SkillNum", AllyCharacter.Skills.Count.ToString());
		TutorialSystem.TutorialFlag(12);
	}

	public List<Skill> GetRandomSkill(int num = 3)
	{
		List<Skill> list = new List<Skill>();
		List<GDESkillData> characterSkillNoOverLap = PlayData.GetCharacterSkillNoOverLap(AllyCharacter.Info, Rare: false);
		for (int i = 0; i < num; i++)
		{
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

	public void OnDrop(PointerEventData eventData)
	{
		if (ItemObject.itemBeingDragged == null || ItemObject.itemBeingDragged.DragItemData == null || ItemObject.itemBeingDragged.DragItemData.Item == null || !ItemObject.itemBeingDragged.DragItemData.Item.GetisEquip || BattleSystem.instance != null)
		{
			return;
		}
		Equip.ItemView = false;
		bool flag = false;
		ItemSlot[] componentsInChildren = Equip.Align.transform.GetComponentsInChildren<ItemSlot>();
		foreach (ItemSlot itemSlot in componentsInChildren)
		{
			if (!itemSlot.Item)
			{
				itemSlot.OnDrop(null);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			Equip.Align.transform.GetChild(0).GetComponent<ItemSlot>().Item.GetComponent<ItemObject>().OnDrop(null);
		}
		Equip.ItemView = true;
		Main.Equip.ItemUpdateFromInven();
	}
}
