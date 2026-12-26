using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using GameDataEditor;

public class SR_AllRandom : SpecialRule, IP_BattleEndOutBattle, IP_BattleEnd, IP_StageStart, IP_BattleStart_Ones
{
	[XmlIgnore]
	public List<CharInfoSkillData> SaveSkill = new List<CharInfoSkillData>();

	public List<Data_Skill> Data_SaveSkill = new List<Data_Skill>();

	public static List<string> Except = new List<string> { GDEItemKeys.Item_Equip_RabbitMask };

	public bool IsExistSkill(Skill skill)
	{
		return SaveSkill.Any((CharInfoSkillData v) => v.Seed == skill.CharinfoSkilldata.Seed);
	}

	public bool IsExistSkill(CharInfoSkillData skill)
	{
		return SaveSkill.Any((CharInfoSkillData v) => v.Seed == skill.Seed);
	}

	public void SkillAdd(CharInfoSkillData skill)
	{
		SaveSkill.Add(skill);
		Data_SaveSkill.Clear();
	}

	public void SkillRemove(CharInfoSkillData skill)
	{
		SaveSkill.Remove(skill);
		Data_SaveSkill.Clear();
	}

	public void SkillSave(CharInfoSkillData skill)
	{
		Data_Skill item = default(Data_Skill);
		if (skill.SKillExtended != null)
		{
			item.ExtendedKey = skill.SKillExtended.Data.Key;
		}
		string text = "";
		text = ((!(skill.SkillInfo.KeyID == "")) ? skill.SkillInfo.KeyID : skill.SkillInfo.Key);
		item.SkillKey = text;
		item.Seed = skill.Seed;
		if (!Data_SaveSkill.Contains(item))
		{
			Data_SaveSkill.Add(item);
		}
	}

	public void SkillLoad()
	{
		foreach (Data_Skill item in Data_SaveSkill)
		{
			CharInfoSkillData charInfoSkillData = new CharInfoSkillData(item);
			foreach (Character item2 in PlayData.TSavedata.Party)
			{
				bool flag = false;
				foreach (CharInfoSkillData skillData in item2.SkillDatas)
				{
					if (charInfoSkillData.SkillInfo.Key == skillData.SkillInfo.Key)
					{
						bool flag2 = false;
						if (charInfoSkillData.SKillExtended == null && skillData.SKillExtended == null)
						{
							flag2 = true;
						}
						else if (charInfoSkillData.SKillExtended != null && skillData.SKillExtended != null && charInfoSkillData.SKillExtended.Data.Key == skillData.SKillExtended.Data.Key)
						{
							flag2 = true;
						}
						if (flag2)
						{
							charInfoSkillData = skillData;
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					break;
				}
			}
			SaveSkill.Add(charInfoSkillData);
		}
		Data_SaveSkill.Clear();
	}

	public override void GameSetting()
	{
		base.GameSetting();
		RuleChange.NoUnChangeablePassive = true;
		RuleChange.NoSpring = true;
		RuleChange.OverlapSkillLimit = 99;
		RuleChange.CharacterRareSkillInfinityGet = true;
		RuleChange.PlusItem.Add(GDEItemKeys.Item_Consume_SkillLock);
		RuleChange.PlusItem.Add(GDEItemKeys.Item_Consume_SkillBookLucy);
		PlayData.TSavedata.ArkPassivePlus = 3;
		for (int i = 0; i < 3; i++)
		{
			PlayData.TSavedata.Passive_Itembase.Add(null);
		}
		for (int j = 0; j < 3; j++)
		{
			if (j < PlayData.TSavedata.Passive_Itembase.Count)
			{
				PlayData.TSavedata.Passive_Itembase[j] = PlayData.GetPassiveRandom();
			}
		}
	}

	public override void ChellangeClear()
	{
		if (SteamManager.Initialized)
		{
			SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[21]);
		}
		base.ChellangeClear();
	}

	public void BattleEndOutBattle()
	{
		foreach (Character item in PlayData.TSavedata.Party)
		{
			ChangeEquipAndSkill(item);
		}
		PassiveLucySkill_Change();
	}

	public static void ChangeEquipAndSkill(Character c)
	{
		List<string> list = new List<string>();
		list.AddRange(Except);
		for (int i = 0; i < c.Equip.Count; i++)
		{
			if (c.Equip[i] == null)
			{
				continue;
			}
			ItemBase item = ItemBase.GetItem(PlayData.GetEquipRandom(c.Equip[i].ItemClassNum, Duplicatepossible: true, list));
			list.Add(item.itemkey);
			ItemEnchant enchant = (c.Equip[i] as Item_Equip).Enchant;
			(item as Item_Equip).Enchant = enchant;
			EquipCurse curse = (c.Equip[i] as Item_Equip).Curse;
			(item as Item_Equip).Curse = curse;
			c.Equip[i] = item;
			c.Equip[i].Init();
			List<IP_EquipItem> list2 = new List<IP_EquipItem>();
			if (c.Equip[i] != null && (c.Equip[i] as Item_Equip).ItemScript is IP_EquipItem)
			{
				list2.Add((c.Equip[i] as Item_Equip).ItemScript as IP_EquipItem);
			}
			foreach (IP_EquipItem item2 in list2)
			{
				if (item2 != null)
				{
					UIManager.inst.StartCoroutine(item2.ItemEquip(c.Equip[i] as Item_Equip));
				}
			}
		}
		int j;
		for (j = 0; j < c.SkillDatas.Count; j++)
		{
			if (c.SkillDatas[j].SkillInfo.Category.Key == GDEItemKeys.SkillCategory_DefultSkill || c.SkillDatas[j].SkillInfo.Key == GDEItemKeys.Skill_S_SacrificeSkill || (PlayData.TSavedata.SpRule is SR_AllRandom && (PlayData.TSavedata.SpRule as SR_AllRandom).SaveSkill.Any((CharInfoSkillData v) => v.Seed == c.SkillDatas[j].Seed)))
			{
				continue;
			}
			GDESkillData gDESkillData = null;
			if (c.SkillDatas[j].SkillInfo.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
			{
				gDESkillData = new GDESkillData(PlayData.PublicRandomSkill());
			}
			else
			{
				bool rare = c.SkillDatas[j].SkillInfo.Rare;
				gDESkillData = PlayData.GetMySkills(c.SkillDatas[j].SkillInfo.User, rare).Random(RandomClassKey.RareSkill(j));
			}
			if (gDESkillData != null)
			{
				Skill_Extended skill_Extended = null;
				if (c.SkillDatas[j].SKillExtended != null)
				{
					skill_Extended = Skill_Extended.DataToExtended(c.SkillDatas[j].SKillExtended.Data);
				}
				c.SkillDatas[j] = new CharInfoSkillData(gDESkillData);
				if (skill_Extended != null)
				{
					c.SkillDatas[j].SKillExtended = Skill_Extended.DataToExtended(skill_Extended.Data);
				}
			}
		}
	}

	private void PassiveLucySkill_Change()
	{
		int num = PlayData.TSavedata.Passive_Itembase.Where((ItemBase v) => v != null).ToList().Count();
		int count = PlayData.TSavedata.Passive_Itembase.Count;
		List<ItemBase> list = new List<ItemBase>();
		list.AddRange(PlayData.GetPassive_NoOverlap(num, null, Duplicatepossible: true, combateffectonly: true));
		for (int num2 = 0; num2 < count; num2++)
		{
			if (num2 < num)
			{
				PlayData.TSavedata.Passive_Itembase[num2] = list[num2];
			}
			else
			{
				PlayData.TSavedata.Passive_Itembase[num2] = null;
			}
		}
		int count2 = PlayData.TSavedata.LucySkills.Count;
		for (int num3 = 0; num3 < count2; num3++)
		{
			GDESkillData gDESkillData = new GDESkillData(PlayData.TSavedata.LucySkills[num3]);
			if (PlayData.TSavedata.LucySkills[num3] == GDEItemKeys.Skill_S_S1_LittleMaid_0_Lucy)
			{
				continue;
			}
			bool flag = gDESkillData.User.Contains("LucyDraw");
			List<Skill> lucySkill = PlayData.GetLucySkill(flag);
			string text = "";
			if (gDESkillData.User == "LucyCurse")
			{
				lucySkill.FindAll((Skill x) => x.MySkill.User == "LucyCurse");
				text = lucySkill.Random(RandomClassKey.Skill0).MySkill.KeyID;
			}
			else
			{
				string randomKey = (flag ? RandomClassKey.LucyDraw : RandomClassKey.LucyRare);
				lucySkill.RemoveAll((Skill s) => !string.IsNullOrEmpty(s.MySkill.LucyPartyDraw) && !PlayData.TSavedata.Party.Any((Character a) => a.KeyData == s.MySkill.LucyPartyDraw));
				text = lucySkill.Random(randomKey).MySkill.KeyID;
			}
			if (!string.IsNullOrEmpty(text))
			{
				PlayData.TSavedata.LucySkills[num3] = text;
				UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
			}
		}
	}

	public void BattleEnd()
	{
		if (BattleSystem.instance.BossBattle && PlayData.TSavedata.StageNum == 2)
		{
			FieldSystem.DelayInput(BattleEndReward());
		}
	}

	public IEnumerator BattleEndReward()
	{
		InventoryManager.Reward(new List<ItemBase> { ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter_Rare) });
		yield return null;
	}

	public void StageStart()
	{
		if (!PlayData.TSavedata.RandomEvent_ChooseEvents.Contains(GDEItemKeys.RandomEvent_RE_BlackSmith))
		{
			PlayData.TSavedata.RandomEvent_ChooseEvents.Add(GDEItemKeys.RandomEvent_RE_BlackSmith);
		}
	}

	public void BattleStart(BattleSystem Ins)
	{
		Ins.Reward.Add(ItemBase.GetItem("RerollBox_SR"));
	}
}
