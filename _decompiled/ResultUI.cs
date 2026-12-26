using System;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ResultUI : UI
{
	public GameObject CharInfoPrefabV2;

	public Transform CharInfoAlignV2;

	public GameObject SkillPrefabV2;

	public Material EnforceMaterial;

	public Sprite Skill_RareImage;

	public Sprite MPSprite;

	public GameObject UseItemPrefab;

	public TextMeshProUGUI ItemCountText;

	public InventoryManager MyInven;

	public InventoryManager ActiveInven;

	public InventoryManager PassiveInven;

	public Transform UseItemAlign;

	public Image TitleImage;

	public Sprite NormalTitleSprite;

	public Sprite ExpertTitleSprite;

	public Sprite GameOverTitleSprite;

	public GameObject ExpertClearobj;

	public GameObject HopeClearObj;

	public GameObject ChallengeObj;

	public GameObject BloodyMistObj;

	public Image HopeClearImage;

	public Image ChallengeImage;

	public TextMeshProUGUI ChallengeText;

	public Image BloodyMistImage;

	public TextMeshProUGUI BloodyMistText;

	public Sprite ExpertClearIcon;

	public List<Sprite> HopeClearIconList;

	public TextMeshProUGUI TryNumText;

	public TextMeshProUGUI DeadCountText;

	public TextMeshProUGUI GoldText;

	public TextMeshProUGUI PlayTimeText;

	public TextMeshProUGUI StageText;

	public Sprite LucyCatSprite;

	public Sprite ItemSkillSprite;

	public GameObject DifficultyObj;

	public GameObject CrimsonObj;

	public HorizontalLayoutGroup DifficultyAlign;

	public Image EndingImage;

	public TextMeshProUGUI EndingText;

	public Sprite EAEndingSprite;

	public Sprite EndlessEndingSprite;

	public Sprite SaveEndingSprite;

	public Sprite NormalEndingSprite;

	public Sprite TrueEndingSprite;

	public EEndingType Etype;

	private List<Result_CharInfoV2> CharObjList = new List<Result_CharInfoV2>();

	public Gamepad_HoldKey Continue_HoldKey;

	private PadBox p;

	public void Init()
	{
		SaveManager.NowData.SaveedKey = "";
		_ = PlayData.TSavedata.Party.Count;
		for (int i = 0; i < 4; i++)
		{
			Result_CharInfoV2 component = UnityEngine.Object.Instantiate(CharInfoPrefabV2, CharInfoAlignV2).GetComponent<Result_CharInfoV2>();
			if (i < PlayData.TSavedata.Party.Count)
			{
				component.On.SetActive(value: true);
				component.Off.SetActive(value: false);
				ChildClear.Clear(component.FaceAlign);
				string text = CharacterSkinData.GetFaceChar(PlayData.TSavedata.Party[i].GetData);
				if (text.IsEmpty())
				{
					text = PlayData.TSavedata.Party[i].GetData.FaceOriginChar_Path;
				}
				AddressableLoadManager.Instantiate(text, AddressableLoadManager.ManageType.Stage, component.FaceAlign);
				_ = (PlayData.TSavedata.Party[i].GetBattleChar as BattleAlly).BasicSkill;
				component.MyInven.CreateInven(PlayData.TSavedata.Party[i].Equip);
				for (int j = 0; j < component.MyInven.Align.transform.childCount; j++)
				{
					component.MyInven.Align.transform.GetChild(j).gameObject.AddComponent<CustomSelectable>();
					component.MyInven.Align.transform.GetChild(j).gameObject.GetComponent<CustomSelectable>().size = new Vector2(75f, 75f);
				}
				string text2 = CharacterSkinData.GetIllustChangePath(PlayData.TSavedata.Party[i].KeyData, (PlayData.TSavedata.Party[i].GetBattleChar as BattleAlly).BasicSkill.MySkill.KeyID, 2);
				if (text2.IsEmpty())
				{
					text2 = new GDESkillData((PlayData.TSavedata.Party[i].GetBattleChar as BattleAlly).BasicSkill.MySkill.KeyID).Image_2_Path;
				}
				AddressableLoadManager.LoadAsyncAction(text2, AddressableLoadManager.ManageType.Stage, component.FixedSkillImage);
				component.FixedSkill.MyChar = PlayData.TSavedata.Party[i].GetBattleChar;
				component.FixedSkill.MySkill = Skill.TempSkill((PlayData.TSavedata.Party[i].GetBattleChar as BattleAlly).BasicSkill.MySkill.KeyID, component.FixedSkill.MyChar);
				component.LevelText.text = "<sprite name=\"Level\"> <sprite=" + (PlayData.TSavedata.Party[i].LV - 1) + ">";
				component.NameText.text = PlayData.TSavedata.Party[i].Name;
				foreach (Skill skill in PlayData.TSavedata.Party[i].GetBattleChar.Skills)
				{
					Result_SkillPrefab component2 = UnityEngine.Object.Instantiate(SkillPrefabV2, component.SkillAlign).GetComponent<Result_SkillPrefab>();
					component2.SkillName.text = skill.MySkill.Name;
					component2.MySkill = skill;
					component2.MyChar = PlayData.TSavedata.Party[i].GetBattleChar;
					string text3 = CharacterSkinData.GetIllustChangePath(skill.Master.Info.KeyData, skill.MySkill.KeyID, 1);
					if (text3.IsEmpty())
					{
						text3 = skill.Image_Button;
					}
					if (!string.IsNullOrEmpty(text3))
					{
						AddressableLoadManager.LoadAsyncAction(text3, AddressableLoadManager.ManageType.Stage, component2.SkillImage);
					}
					if (skill.MySkill.Rare)
					{
						component2.SkillBarImage.sprite = Skill_RareImage;
					}
					if (component2.MySkill.Enforce)
					{
						component2.SkillName.text += "+";
						component2.SkillName.color = SkillButton.EnforceColor;
						component2.SkillName.fontSharedMaterial = EnforceMaterial;
					}
					else if (component2.MySkill.Enforce_Weak || component2.MySkill.Enforce_CantUse)
					{
						component2.SkillName.color = SkillButton.EnforceWeakColor;
					}
				}
				CharObjList.Add(component);
			}
			else
			{
				component.On.SetActive(value: false);
				component.Off.SetActive(value: true);
			}
		}
		Result_CharInfoV2 component3 = UnityEngine.Object.Instantiate(CharInfoPrefabV2, CharInfoAlignV2).GetComponent<Result_CharInfoV2>();
		foreach (GameObject lucyObject in component3.LucyObjects)
		{
			lucyObject.SetActive(value: true);
		}
		foreach (GameObject charObject in component3.CharObjects)
		{
			charObject.SetActive(value: false);
		}
		component3.NameText.text = ScriptLocalization.Name_Character.Lucy;
		GameObject gameObject = AddressableLoadManager.Instantiate(CharacterSkinData.GetLucySkinData().FaceOriginChar_Path, AddressableLoadManager.ManageType.Stage, component3.FaceAlign);
		if (SaveManager.NowData.LucySkin == "skin_3")
		{
			gameObject.GetComponent<Image>().sprite = LucyCatSprite;
		}
		int num = 0;
		for (int k = 0; k < component3.MPAlignV2.transform.childCount; k++)
		{
			component3.MPAlignV2.transform.GetChild(k).gameObject.SetActive(value: true);
			if (k < PlayData.AP)
			{
				component3.MPAlignV2.transform.GetChild(k).GetComponent<Image>().sprite = MPSprite;
				num++;
			}
		}
		component3.LevelText.text = "<sprite name=\"Mana\"> <sprite=" + (num - 1) + ">";
		foreach (string lucySkill in PlayData.TSavedata.LucySkills)
		{
			Result_SkillPrefab component4 = UnityEngine.Object.Instantiate(SkillPrefabV2, component3.SkillAlign).GetComponent<Result_SkillPrefab>();
			GDESkillData gDESkillData = new GDESkillData(lucySkill);
			component4.SkillName.text = gDESkillData.Name;
			component4.MyChar = PlayData.BattleLucy;
			component4.MySkill = Skill.TempSkill(gDESkillData.Key, PlayData.BattleLucy, PlayData.TempBattleTeam).CloneSkill();
			AddressableLoadManager.LoadAsyncAction(gDESkillData.Image_1_Path, AddressableLoadManager.ManageType.Stage, component4.SkillImage);
			if (gDESkillData.Rare)
			{
				component4.SkillBarImage.sprite = Skill_RareImage;
			}
		}
		int num2 = 0;
		foreach (ItemBase item2 in PlayData.TSavedata.Inventory)
		{
			if (item2 != null)
			{
				num2++;
			}
		}
		ItemCountText.text = string.Format(ScriptLocalization.UI_ResultUI.ItemCount, num2);
		MyInven.CreateInven(PlayData.TSavedata.Inventory);
		for (int l = 0; l < MyInven.Align.transform.childCount; l++)
		{
			MyInven.Align.transform.GetChild(l).gameObject.AddComponent<CustomSelectable>();
			MyInven.Align.transform.GetChild(l).gameObject.GetComponent<CustomSelectable>().size = new Vector2(75f, 75f);
		}
		PassiveInven.CreateInven(PlayData.TSavedata.Passive_Itembase);
		for (int m = 0; m < PassiveInven.Align.transform.childCount; m++)
		{
			if (PassiveInven.InventoryItems[m] != null)
			{
				PassiveInven.Align.transform.GetChild(m).gameObject.AddComponent<CustomSelectable>();
				PassiveInven.Align.transform.GetChild(m).gameObject.GetComponent<CustomSelectable>().size = new Vector2(75f, 75f);
			}
		}
		List<string> list = new List<string>();
		for (int n = 0; n < PlayData.TSavedata.UseItemKeys.Count; n++)
		{
			ItemBase item = ItemBase.GetItem(PlayData.TSavedata.UseItemKeys[n]);
			if (item == null)
			{
				continue;
			}
			if (list.Count > 0)
			{
				if (list.Contains(item.itemkey))
				{
					continue;
				}
				int num3 = 0;
				foreach (string useItemKey in PlayData.TSavedata.UseItemKeys)
				{
					if (item.itemkey == ItemBase.GetItem(useItemKey).itemkey)
					{
						num3++;
					}
				}
				GameObject gameObject2 = UnityEngine.Object.Instantiate(UseItemPrefab, UseItemAlign);
				if (PlayData.TSavedata.UseItemKeys[n] == GDEItemKeys.Item_Misc_Item_Skill)
				{
					gameObject2.GetComponent<UseItemPrefab>().MyImage.sprite = ItemSkillSprite;
				}
				else
				{
					gameObject2.GetComponent<UseItemPrefab>().MyImage.sprite = item.GetSprite;
				}
				if (num3 > 1)
				{
					gameObject2.GetComponent<UseItemPrefab>().ItemCount.gameObject.SetActive(value: true);
					gameObject2.GetComponent<UseItemPrefab>().ItemCount.text = num3.ToString();
				}
				gameObject2.AddComponent<CustomSelectable>();
				gameObject2.GetComponent<CustomSelectable>().size = new Vector2(75f, 75f);
				list.Add(item.itemkey);
				continue;
			}
			int num4 = 0;
			foreach (string useItemKey2 in PlayData.TSavedata.UseItemKeys)
			{
				if (item.itemkey == ItemBase.GetItem(useItemKey2).itemkey)
				{
					num4++;
				}
			}
			GameObject gameObject3 = UnityEngine.Object.Instantiate(UseItemPrefab, UseItemAlign);
			if (PlayData.TSavedata.UseItemKeys[n] == GDEItemKeys.Item_Misc_Item_Skill)
			{
				gameObject3.GetComponent<UseItemPrefab>().MyImage.sprite = ItemSkillSprite;
			}
			else
			{
				gameObject3.GetComponent<UseItemPrefab>().MyImage.sprite = item.GetSprite;
			}
			if (num4 > 1)
			{
				gameObject3.GetComponent<UseItemPrefab>().ItemCount.gameObject.SetActive(value: true);
				gameObject3.GetComponent<UseItemPrefab>().ItemCount.text = num4.ToString();
			}
			list.Add(item.itemkey);
		}
		PlayData.TSavedata.UseItemKeys.Clear();
		if (SaveManager.Difficalty == 0)
		{
			TitleImage.sprite = NormalTitleSprite;
			ExpertClearobj.SetActive(value: false);
			DifficultyObj.SetActive(value: false);
		}
		if (SaveManager.Difficalty == 2)
		{
			TitleImage.sprite = ExpertTitleSprite;
			ExpertClearobj.SetActive(value: true);
			DifficultyObj.SetActive(value: true);
		}
		if (PlayData.TSavedata.HopeMode)
		{
			if (PlayData.TSavedata.HopeModeLevel > 0)
			{
				HopeClearImage.sprite = HopeClearIconList[PlayData.TSavedata.HopeModeLevel - 1];
				DifficultyObj.SetActive(value: true);
				HopeClearImage.gameObject.SetActive(value: true);
				HopeClearObj.SetActive(value: true);
			}
		}
		else
		{
			HopeClearObj.SetActive(value: false);
		}
		if (PlayData.TSavedata.SpRule != null)
		{
			DifficultyObj.SetActive(value: true);
			AddressableLoadManager.LoadAsyncAction(new GDESpecialRuleData(PlayData.SpalcialRule).Icon_Path, AddressableLoadManager.ManageType.Stage, ChallengeImage);
			ChallengeObj.gameObject.SetActive(value: true);
			ChallengeText.text = new GDESpecialRuleData(PlayData.SpalcialRule).Name;
		}
		else
		{
			ChallengeObj.gameObject.SetActive(value: false);
		}
		if (PlayData.TSavedata.CrimsonChest_0 || PlayData.TSavedata.CrimsonChest_1 || PlayData.TSavedata.CrimsonChest_2)
		{
			CrimsonObj.SetActive(value: true);
		}
		else
		{
			CrimsonObj.SetActive(value: false);
		}
		if (PlayData.TSavedata.bMist != null)
		{
			DifficultyObj.SetActive(value: true);
			BloodyMistObj.SetActive(value: true);
			int level = PlayData.TSavedata.bMist.Level;
			Sprite sprite = ((level == 3 && PlayData.TSavedata.bMist.Level3_Option == 0) ? AddressableLoadManager.LoadAsyncCompletion<Sprite>("Assets/GDEDatas/Image/BloodyMist/3_Pain.png", AddressableLoadManager.ManageType.Stage) : ((level != 4 || PlayData.TSavedata.bMist.Level3_Option != 0) ? AddressableLoadManager.LoadAsyncCompletion<Sprite>(new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_BloodyMist).Sprites_Path[level - 1], AddressableLoadManager.ManageType.Stage) : AddressableLoadManager.LoadAsyncCompletion<Sprite>("Assets/GDEDatas/Image/BloodyMist/4_Pain.png", AddressableLoadManager.ManageType.Stage)));
			BloodyMistImage.sprite = sprite;
			BloodyMistText.text = ScriptLocalization.System_Mode.BloodyMist + " " + PlayData.TSavedata.bMist.Level;
			List<string> list2 = new List<string>();
			string text4 = "<b>" + ScriptLocalization.System_Mode.BloodyMist + " " + level + "</b>\n" + string.Format(ScriptLocalization.UI_Tooltip_BMist.ArkPlusUseNum + "\n", level);
			list2.Add(BloodyMist.LV1_Penalty);
			list2.Add(BloodyMist.LV2_Penalty);
			list2.Add(BloodyMist.LV3_Penalty);
			list2.Add(BloodyMist.LV4_Penalty);
			for (int num5 = 0; num5 < level; num5++)
			{
				text4 = text4 + list2[num5] + "\n";
			}
			BloodyMistObj.GetComponent<SimpleTooltip>().TooltipString = text4;
		}
		else
		{
			BloodyMistObj.SetActive(value: false);
		}
		int num6 = 0;
		foreach (Character item3 in PlayData.TSavedata.Party)
		{
			if (item3.GetBattleChar.IsDead)
			{
				num6++;
			}
		}
		TryNumText.text = string.Format(ScriptLocalization.UI_SaveLoad.LoopNum, SaveManager.NowData.TryNum);
		DeadCountText.text = string.Format(ScriptLocalization.UI_ResultUI.PartyCount, num6);
		GoldText.text = PlayData.TSavedata._Gold + "G";
		long timeTick = PlayData.TSavedata.TimeTick;
		DateTime dateTime = new DateTime(2100, 1, 2, 0, 0, 0);
		dateTime += new TimeSpan(timeTick);
		PlayTimeText.text = $"{int.Parse(dateTime.Hour.ToString()):00}" + ":" + $"{int.Parse(dateTime.Minute.ToString()):00}" + ":" + $"{int.Parse(dateTime.Second.ToString()):00}";
		switch (PlayData.TSavedata.StageNum)
		{
		case 0:
			StageText.text = ScriptLocalization.UI_Field_StageName._1 + " 1";
			break;
		case 1:
			StageText.text = ScriptLocalization.UI_Field_StageName._1 + " 2";
			break;
		case 2:
			StageText.text = ScriptLocalization.UI_Field_StageName._2 + " 1";
			break;
		case 3:
			StageText.text = ScriptLocalization.UI_Field_StageName._2 + " 2";
			break;
		case 4:
			StageText.text = ScriptLocalization.UI_Field_StageName._3;
			break;
		case 5:
			StageText.text = ScriptLocalization.UI_Collections_MonsterInfo.Stage4;
			break;
		}
		if (PlayData.TSavedata.NowStageMapKey == GDEItemKeys.Stage_Stage_Crimson)
		{
			StageText.text = ScriptLocalization.UI_Collections_MonsterInfo.StageCrimson;
		}
		if (PlayData.TSavedata.NowStageMapKey == "MasterMap")
		{
			StageText.text = "???";
		}
		if (PlayData.TSavedata.NowStageMapKey == "MasterMap2")
		{
			StageText.text = "???";
		}
		switch (Etype)
		{
		case EEndingType.Endless:
			EndingImage.sprite = EndlessEndingSprite;
			EndingText.text = ScriptLocalization.UI_ResultUI.Ending_Endless;
			break;
		case EEndingType.Save:
			EndingImage.sprite = SaveEndingSprite;
			EndingText.text = ScriptLocalization.UI_ResultUI.Ending_Save;
			break;
		case EEndingType.EA:
			EndingImage.sprite = EAEndingSprite;
			EndingText.text = ScriptLocalization.UI_ResultUI.Ending_EA;
			break;
		case EEndingType.Normal:
			SaveManager.NowData.statistics.NormalEndingClear = true;
			EndingImage.sprite = NormalEndingSprite;
			EndingText.text = "";
			break;
		case EEndingType.TrueEnd:
			SaveManager.NowData.statistics.TrueEndingClear = true;
			EndingImage.sprite = TrueEndingSprite;
			EndingText.text = "";
			StageText.text = "???";
			break;
		}
		Canvas.ForceUpdateCanvases();
		p = GamepadManager.InstantiateBox(CharObjList[0].MyInven.Align.transform.GetChild(0), new Vector2(75f, 75f));
		if (GamepadManager.IsPad)
		{
			EventSystem.current.SetSelectedGameObject(null);
			EventSystem.current.SetSelectedGameObject(CharObjList[0].MyInven.Align.transform.GetChild(0).gameObject);
		}
	}

	private void LayoutSetting()
	{
	}

	public override void Start()
	{
		Init();
		base.Start();
	}

	private void Update()
	{
		DifficultyAlign.enabled = !DifficultyAlign.enabled;
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = false;
			if (p != null)
			{
				p.gameObject.SetActive(value: true);
				if (EventSystem.current.currentSelectedGameObject == null)
				{
					EventSystem.current.SetSelectedGameObject(p.transform.parent.gameObject);
				}
				if (p.transform.parent.gameObject != EventSystem.current.currentSelectedGameObject)
				{
					p.Move(EventSystem.current.currentSelectedGameObject.transform, EventSystem.current.currentSelectedGameObject.GetComponent<CustomSelectable>().size);
				}
			}
		}
		else
		{
			p?.gameObject.SetActive(value: false);
		}
		if (Continue_HoldKey.GetHoldKeyDown())
		{
			ContinueClick();
		}
	}

	public void ContinueClick()
	{
		PlayData.TSavedata.IsResult = true;
		SelfDestroy();
	}
}
