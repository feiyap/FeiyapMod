using System.Collections.Generic;
using GameDataEditor;

public class S_ProgramMaster_1 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.atk * 1.8f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
		List<Skill> list2 = new List<Skill>();
		if (list.Count >= 2)
		{
			list.Remove(list.Random(BChar.GetRandomClass().Target));
		}
		foreach (BattleChar item in list)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_ProgramMaster_1_Select, item, item.MyTeam);
			foreach (Skill_Extended allExtended in skill.AllExtendeds)
			{
				if (allExtended is S_ProgramMaster_1_Select)
				{
					(allExtended as S_ProgramMaster_1_Select).MasterChar = BChar;
				}
			}
			list2.Add(skill);
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list2, Del, "", back: false, ManaView: false));
	}

	public void Del(SkillButton Mybutton)
	{
		Mybutton.CharData.Damage(BChar, (int)(BChar.GetStat.atk * 1.8f), Cri: false);
		Mybutton.CharData.BuffAdd(GDEItemKeys.Buff_B_ProgramMaster_1_Select_T, BChar);
		if (SaveManager.Difficalty != 2)
		{
			return;
		}
		List<Skill> list = new List<Skill>();
		foreach (Skill skill2 in BattleSystem.instance.AllyTeam.Skills)
		{
			if (Mybutton.CharData == skill2.MyButton.CharData)
			{
				list.Add(skill2);
			}
		}
		if (list.Count >= 1)
		{
			Skill skill = list.Random(BChar.GetRandomClass().Main);
			int num = skill.AP;
			if (num >= 2)
			{
				num = 2;
			}
			skill.MyButton.WasteForce(use: false);
			BattleSystem.instance.AllyTeam.AP -= num;
		}
	}
}
