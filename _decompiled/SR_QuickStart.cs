using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class SR_QuickStart : SpecialRule, IP_StageStart
{
	private int skillCount;

	private int AllSelectCount;

	private List<Skill> tempSkill = new List<Skill>();

	private static List<string> _Except_Item = new List<string> { GDEItemKeys.Item_Passive_blackRabbit };

	public static List<string> Except_Item => _Except_Item;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override void ChellangeClear()
	{
		if (SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[24]);
		}
		base.ChellangeClear();
	}

	public override void GameSetting()
	{
		RuleChange.PlusSoul = 4;
		RuleChange.PlusGold = 340;
		OpenSpecialStore = true;
		PlayData.TSavedata.SoulUpgrade.AP = 2;
		PlayData.TSavedata.SoulUpgrade.SkillDraw = 3;
		RuleChange.DeleteStartItem.Add(GDEItemKeys.Item_Misc_Item_Key);
	}

	public override PickSetting PickSetting()
	{
		PickSetting pickSetting = new PickSetting();
		PickBanSetting(pickSetting);
		return pickSetting;
	}

	private void PickBanSetting(PickSetting p)
	{
		if (PlayData.TSavedata.StageNum == 0)
		{
			return;
		}
		p.BanCharacter.Clear();
		if (PlayData.TSavedata.DonAliveChars.Count > 0)
		{
			p.BanCharacter.AddRange(PlayData.TSavedata.DonAliveChars);
			return;
		}
		int num = 7;
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Character, out dataKeys);
		List<GDECharacterData> list = new List<GDECharacterData>();
		foreach (string i in dataKeys)
		{
			GDECharacterData gDECharacterData = new GDECharacterData(i);
			if (PlayData.TSavedata.DonAliveChars.Find((string d) => d == i) == null && !gDECharacterData.Off)
			{
				if (!gDECharacterData.Lock)
				{
					list.Add(gDECharacterData);
				}
				else if (gDECharacterData.Lock && SaveManager.IsUnlock(gDECharacterData.Key, SaveManager.NowData.unlockList.UnlockCharacter))
				{
					list.Add(gDECharacterData);
				}
			}
		}
		for (int num2 = 0; num2 < num; num2++)
		{
			GDECharacterData gDECharacterData2 = list.Random();
			if (num2 < num - 1)
			{
				p.BanCharacter.Add(gDECharacterData2.Key);
				list.Remove(gDECharacterData2);
				if (gDECharacterData2.Key == GDEItemKeys.Character_TW_Blue)
				{
					p.BanCharacter.Add(GDEItemKeys.Character_TW_Red);
					list.Remove(list.Find((GDECharacterData a) => a.Key == GDEItemKeys.Character_TW_Red));
					num--;
				}
				if (gDECharacterData2.Key == GDEItemKeys.Character_TW_Red)
				{
					p.BanCharacter.Add(GDEItemKeys.Character_TW_Blue);
					list.Remove(list.Find((GDECharacterData a) => a.Key == GDEItemKeys.Character_TW_Blue));
					num--;
				}
			}
			else if (gDECharacterData2.Key == GDEItemKeys.Character_TW_Blue || gDECharacterData2.Key == GDEItemKeys.Character_TW_Red)
			{
				num++;
			}
			else
			{
				p.BanCharacter.Add(gDECharacterData2.Key);
				list.Remove(gDECharacterData2);
			}
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		foreach (GDECharacterData item in list)
		{
			if (item.Role.Key == GDEItemKeys.CharRole_Role_DPS)
			{
				flag = true;
			}
			if (item.Role.Key == GDEItemKeys.CharRole_Role_Tank)
			{
				flag2 = true;
			}
			if (item.Role.Key == GDEItemKeys.CharRole_Role_Support)
			{
				flag3 = true;
			}
		}
		if (!flag || !flag2 || !flag3)
		{
			PickBanSetting(p);
		}
	}

	public void StageStart()
	{
		if (PlayData.TSavedata.StageNum == 0)
		{
			SaveManager.NowData.TimeMoney -= 5;
			if (SaveManager.NowData.TimeMoney < 0)
			{
				SaveManager.NowData.TimeMoney = 0;
			}
			PlayData.TSavedata.StageNum = 2;
			FieldSystem.DelayInput(FieldSystem.instance._ReturnArkbutton(clear: false));
		}
	}

	public void SkillSelect(List<Skill> list)
	{
		if (list == null || list.Count <= 0)
		{
			List<Skill> list2 = new List<Skill>();
			foreach (BattleAlly battleally in PlayData.Battleallys)
			{
				list2.AddRange(GetRandomSkill(battleally));
			}
			tempSkill = list2;
		}
		else
		{
			tempSkill = list;
		}
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			List<GDESkillData> list3 = new List<GDESkillData>();
			list3 = Character.DataToSkill(PlayData.TSavedata.Party[i].SkillDatas);
			for (int j = 0; j < list3.Count && !(list3[j].Key == GDEItemKeys.Skill_S_DefultSkill_0) && !(list3[j].Key == GDEItemKeys.Skill_S_DefultSkill_1) && !(list3[j].Key == GDEItemKeys.Skill_S_DefultSkill_2); j++)
			{
				for (int k = 0; k < tempSkill.Count; k++)
				{
					if (tempSkill[k].Master.Info == PlayData.TSavedata.Party[i])
					{
						tempSkill.Remove(tempSkill[k]);
					}
				}
			}
		}
		if (AllSelectCount >= 4)
		{
			foreach (Skill item in tempSkill)
			{
				bool flag = false;
				if (!item.Enforce)
				{
					flag = true;
				}
				if (flag)
				{
					List<Skill_Extended> enforce = PlayData.GetEnforce(Weak: false, item);
					item.ExtendedAdd_Battle(enforce.Random());
				}
			}
		}
		SkillButton.SkillClickDel skillClickDel = SkillAdd;
		FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(tempSkill, skillClickDel, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: true, ShowMySkillBtn: true));
	}

	private void SkillSelect_Rare()
	{
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			GDESkillData gDESkillData = PlayData.GetMySkills(PlayData.TSavedata.Party[i].KeyData, Rare: true).Random(RandomClassKey.RareSkill(i));
			if (gDESkillData != null)
			{
				list.Add(Skill.TempSkill(gDESkillData.KeyID, PlayData.Battleallys[i], PlayData.TempBattleTeam));
			}
		}
		FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, SkillAdd, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: true, ShowMySkillBtn: true));
	}

	private IEnumerator Co_LevelUp()
	{
		yield return null;
		foreach (CharFace charInfo in UIManager.inst.CharstatUI.GetComponent<CharStatV4>().CharInfos)
		{
			for (int i = 0; i < 2; i++)
			{
				charInfo.LevelUp();
				if (charInfo.AllyCharacter.Info.Passive != null && charInfo.AllyCharacter.Info.Passive is IP_LevelUp iP_LevelUp)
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
		}
	}

	private void SkillAdd(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.Info.UseSoulStone(Mybutton.Myskill);
		UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
		tempSkill.Remove(Mybutton.Myskill);
		skillCount++;
		if (skillCount < 3)
		{
			SkillSelect(tempSkill);
		}
		else
		{
			AllSelectCount++;
			tempSkill.Clear();
			skillCount = 0;
			if (AllSelectCount == 2 && skillCount == 0)
			{
				skillCount = -1;
				SkillSelect_Rare();
			}
			if (AllSelectCount < 5)
			{
				SkillSelect(tempSkill);
			}
		}
		if (AllSelectCount >= 5)
		{
			skillCount = 0;
			tempSkill.Clear();
			DrawSkillSelect(null);
		}
	}

	public void DrawSkillAdd(SkillButton Mybutton)
	{
		PlayData.TSavedata.LucySkills.Add(Mybutton.Myskill.MySkill.KeyID);
		UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
		skillCount++;
		tempSkill.Remove(Mybutton.Myskill);
		if (skillCount < 3)
		{
			DrawSkillSelect(tempSkill);
		}
		else
		{
			FieldSystem.DelayInput(Co_LevelUp());
		}
	}

	private void DrawSkillSelect(List<Skill> list)
	{
		if (list == null || list.Count <= 0)
		{
			tempSkill = CharStatV4.ReturnLucyDrawCard(9);
		}
		else
		{
			tempSkill = list;
		}
		SkillButton.SkillClickDel skillClickDel = DrawSkillAdd;
		FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(tempSkill, skillClickDel, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: true, ShowMySkillBtn: true, ShowFace: false));
	}

	public List<Skill> GetRandomSkill(BattleAlly AllyCharacter)
	{
		List<Skill> list = new List<Skill>();
		List<GDESkillData> characterSkillNoOverLap = PlayData.GetCharacterSkillNoOverLap(AllyCharacter.Info, Rare: false);
		for (int i = 0; i < 2; i++)
		{
			GDESkillData gDESkillData = characterSkillNoOverLap.RandomSkill(AllyCharacter.Info);
			characterSkillNoOverLap.Remove(gDESkillData);
			list.Add(Skill.TempSkill(gDESkillData.Key, AllyCharacter, PlayData.TempBattleTeam).CloneSkill());
			if (!SaveManager.IsUnlock(gDESkillData.Key, SaveManager.NowData.unlockList.SkillPreView))
			{
				SaveManager.NowData.unlockList.SkillPreView.Add(gDESkillData.Key);
			}
		}
		return list;
	}

	public override List<ItemBase> StoreItems()
	{
		List<ItemBase> list = new List<ItemBase>();
		list.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_RWEnterItem));
		list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Herb, 2));
		list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SodaWater, 2));
		list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread, 3));
		list.Add(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion)[0]);
		list.Add(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion)[0]);
		list.Add(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion)[0]);
		list.Add(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetPotion)[0]);
		List<ItemBase> equip_NoOverlap = PlayData.GetEquip_NoOverlap(1, 5, Duplicatepossible: false, Except_Item);
		list.AddRange(equip_NoOverlap);
		List<ItemBase> equip_NoOverlap2 = PlayData.GetEquip_NoOverlap(2, 6, Duplicatepossible: false, Except_Item);
		list.AddRange(equip_NoOverlap2);
		List<ItemBase> equip_NoOverlap3 = PlayData.GetEquip_NoOverlap(3, 7, Duplicatepossible: false, Except_Item);
		list.AddRange(equip_NoOverlap3);
		List<ItemBase> passive_NoOverlap = PlayData.GetPassive_NoOverlap(8, Except_Item);
		list.AddRange(passive_NoOverlap);
		list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter, 3));
		list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookInfinity, 1));
		list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter_Rare, 1));
		list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookSuport, 1));
		list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookLucy, 1));
		list.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key, 2));
		foreach (ItemBase item in list)
		{
			if (item is Item_Equip)
			{
				(item as Item_Equip).Curse = EquipCurse.NewCurse(item as Item_Equip, GDEItemKeys.CurseList_Curse_powerfulCurse);
				(item as Item_Equip)._Isidentify = true;
			}
		}
		return list;
	}

	public override int StoreItemPrice(ItemBase item)
	{
		int result = 5;
		if (item is Item_Potions)
		{
			result = 10;
		}
		if (item is Item_Equip)
		{
			switch ((item as Item_Equip).ItemClassNum)
			{
			case 1:
				result = 20;
				break;
			case 2:
				result = 30;
				break;
			case 3:
				result = 50;
				break;
			}
		}
		if (item is Item_Passive)
		{
			result = 40;
		}
		if (item.itemkey == GDEItemKeys.Item_Misc_RWEnterItem)
		{
			result = 80;
		}
		if (item.itemkey == GDEItemKeys.Item_Misc_Item_Key)
		{
			result = 15;
		}
		if (item.itemkey == GDEItemKeys.Item_Consume_SkillBookCharacter)
		{
			result = 10;
		}
		if (item.itemkey == GDEItemKeys.Item_Consume_SkillBookCharacter_Rare)
		{
			result = 30;
		}
		if (item.itemkey == GDEItemKeys.Item_Consume_SkillBookLucy)
		{
			result = 30;
		}
		if (item.itemkey == GDEItemKeys.Item_Consume_SkillBookInfinity)
		{
			result = 20;
		}
		if (item.itemkey == GDEItemKeys.Item_Consume_SkillBookSuport)
		{
			result = 15;
		}
		return result;
	}
}
