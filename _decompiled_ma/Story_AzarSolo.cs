using System;
using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

[Serializable]
public class Story_AzarSolo : SpecialRule, IP_BattleStart_Ones, IP_StageStart, IP_ManaUp, IP_BattleEnd, IP_BattleEnd_Defeat
{
	public bool LucyS;

	public bool BattleStory;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BattleStart(BattleSystem Ins)
	{
	}

	public override void GameSetting()
	{
		PlayData.TSavedata.LucySkillList_Legendary.Add(SaveManager.NowData._lucyBasicSkillKey);
		PlayData.TSavedata.IdentifyItems.Add(GDEItemKeys.Item_Scroll_Scroll_Identify);
		PlayData.TSavedata.IdentifyItems.Add(GDEItemKeys.Item_Scroll_Scroll_Uncurse);
		PlayData.TSavedata.IdentifyItems.Add(GDEItemKeys.Item_Scroll_Scroll_Midas);
		PlayData.TSavedata.PassiveList.Add(GDEItemKeys.Item_Passive_CursedMask);
		FieldSystem.PartyAdd(new GDECharacterData(GDEItemKeys.Character_Azar));
		FieldSystem.PartyAdd(new GDECharacterData(GDEItemKeys.Character_LucyC));
		PlayData.TSavedata.Party[0].SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_Public_3));
		PlayData.TSavedata.Party[0].SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_Public_2));
		PlayData.TSavedata.Party[1].SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_Public_14));
		PlayData.TSavedata.Party[1].SkillDatas.Add(new CharInfoSkillData(GDEItemKeys.Skill_S_Public_13));
		PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Add(GDEItemKeys.RandomEvent_RE_BlackMarket);
		PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Add(GDEItemKeys.RandomEvent_RE_TrialofStrength);
		PlayData.TSavedata.RandomEvent_ChooseEvents_Rare.Add(GDEItemKeys.RandomEvent_RE_TrialofBrave);
		RuleChange.CharacterSkillMin = 7;
		RuleChange.PartyManaUnlock = true;
		PlusStat.RES_CC = 85f;
		RuleChange.PlusFirstTurnDraw = 1;
		RuleChange.SkillBookPlusNum = 1;
		RuleChange.CantNewPartymember = true;
		RuleChange.NoSpring = true;
		RuleChange.PlusMana = 1;
		RuleChange.NoGameOverAfterBattle = true;
		PlayData.TSavedata.AzarSoloTry = 0;
	}

	public void SkillAdd(SkillButton Mybutton)
	{
		PlayData.TSavedata.LucySkills.Add(Mybutton.Myskill.MySkill.KeyID);
	}

	public void StageStart()
	{
		PlayData.TSavedata.EnemyQueueList.Add(GDEItemKeys.EnemyQueue_CrimsonQueue_E_4);
		SaveManager.savemanager.ProgressOneSave();
	}

	public void ManaUp()
	{
		List<string> obj = new List<string>
		{
			PlayData.LucyRandomSkill(),
			PlayData.LucyRandomSkill()
		};
		List<Skill> list = new List<Skill>();
		foreach (string item in obj)
		{
			list.Add(Skill.TempSkill(item, PlayData.BattleLucy, PlayData.TempBattleTeam));
		}
		FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, SkillAdd, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: true, ShowMySkillBtn: true, ShowFace: false));
	}

	public void BattleEnd()
	{
		if (!BattleStory)
		{
			BattleStory = true;
			FieldSystem.instance.BattleAfterDelegate = BattleAfterDel;
		}
	}

	public void BattleAfterDel()
	{
		AddressableLoadManager.Instantiate("Assets/Map/LucyStory4/Story4LucyParty.prefab", AddressableLoadManager.ManageType.Stage, Vector3.zero, Quaternion.identity, FieldSystem.instance.FieldMap.transform);
	}

	public IEnumerator Co_BattleEnd_Defeat()
	{
		if (PlayData.BattleNoGameover)
		{
			yield break;
		}
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out());
		int num = PlayData.TSavedata.AzarSoloTry;
		UIManager.DestroyAllUI();
		FieldSystem.instance.ClearMap();
		yield return new WaitForSeconds(1f);
		PlayData.TSavedata = new TempSaveData();
		SaveManager.savemanager.TempSaveLoadFile();
		SaveManager.savemanager.OneSaveLoad();
		PlayData.TSavedata.IsLoaded = true;
		UIManager.InstantiateActiveAddressable(UIManager.inst.AR_FightingChanceUI, AddressableLoadManager.ManageType.Stage).GetComponent<FightingChanceUI>().Init(num);
		yield return new WaitForSeconds(4f);
		FieldSystem.LoadOneSaveMap();
		PlayData.TSavedata.IsLoaded = false;
		FieldSystem.instance.Player.SetActive(value: true);
		num++;
		foreach (Character item in PlayData.TSavedata.Party)
		{
			if (item.Incapacitated)
			{
				item.Incapacitated = false;
			}
			item.HealHP(99);
		}
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In());
		PlayData.TSavedata.AzarSoloTry = num;
		UIManager.inst.FadePlayerstop.enabled = false;
		RandomManager.NewBattleRandom(num);
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (PlayData.TSavedata.AzarSoloTry >= 3)
		{
			RuleChange.NoGameOverAfterBattle = false;
		}
	}
}
