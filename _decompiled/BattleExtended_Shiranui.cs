using System.Collections.Generic;
using GameDataEditor;

public class BattleExtended_Shiranui : PassiveBase, IP_BattleStart_UIOnBefore
{
	public static BattleExtended_Shiranui ins;

	public static List<string> BonusCardList = new List<string> { "S_Shiranui_Bonus_1", "S_Shiranui_Bonus_2", "S_Shiranui_Bonus_3" };

	public List<string> list = new List<string>();

	public List<string> list2 = new List<string>();

	public void BattleStartUIOnBefore(BattleSystem Ins)
	{
		ins = this;
		GDECharacterData allyData = new GDECharacterData("AllyDoll");
		Character character = new Character();
		character.Set_AllyData(allyData);
		character.BasicSkill = new CharInfoSkillData("S_AllyDoll_0");
		BattleAlly battleAlly = Ins.CreatTempAlly(character);
		Skill skill = Skill.TempSkill("S_AllyDoll_0", battleAlly, Ins.AllyTeam);
		battleAlly.MyBasicSkill.SkillInput(skill.CloneSkill(Perfect: true));
		battleAlly.BattleBasicskillRefill = skill.CloneSkill(Perfect: true);
		int num = 0;
		for (int i = 0; i < Ins.AllyTeam.Chars.Count; i++)
		{
			if (Ins.AllyTeam.Chars[i] == battleAlly)
			{
				num = i;
			}
		}
		Ins.AllyTeam.Skills_Basic[num] = skill.CloneSkill(Perfect: true);
		battleAlly.BuffAdd(GDEItemKeys.Buff_B_AllyDoll_Hp0Effect, battleAlly, hide: false, 999);
		character.Equip.Clear();
	}

	public void GetBonusCard()
	{
		if (list == null || list.Count == 0)
		{
			list.AddRange(BonusCardList);
		}
		string text = list.Random(BattleSystem.instance.AllyTeam.LucyAlly.GetRandomClass().Main);
		list.Remove(text);
		Skill skill = Skill.TempSkill(text, BattleSystem.instance.AllyTeam.LucyAlly, BattleSystem.instance.AllyTeam);
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
	}

	public void GetBonusCard2()
	{
		if (list2 == null || list2.Count == 0)
		{
			list2.AddRange(BonusCardList);
		}
		string text = list2.Random(BattleSystem.instance.AllyTeam.LucyAlly.GetRandomClass().Main);
		list2.Remove(text);
		Skill skill = Skill.TempSkill(text, BattleSystem.instance.AllyTeam.LucyAlly, BattleSystem.instance.AllyTeam);
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
	}
}
