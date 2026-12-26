using System.Collections.Generic;
using GameDataEditor;

public class S_LucyC_6 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		bool flag = false;
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_LucyC_P_Ex) != null || skill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_LucyC_P_Ex2) != null)
			{
				flag = true;
			}
		}
		List<Skill> list = new List<Skill>();
		if (flag)
		{
			return;
		}
		List<Skill> list2 = new List<Skill>();
		foreach (Skill skill2 in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill2 != MySkill)
			{
				list2.Add(skill2);
			}
		}
		LucyC_P_Ex lucyC_P_Ex = Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_LucyC_P_Ex2) as LucyC_P_Ex2;
		lucyC_P_Ex.User = BChar;
		list2[0].ExtendedAdd(lucyC_P_Ex);
		foreach (Skill item in BattleSystem.instance.AllyTeam.Skills_Deck)
		{
			if (item.Master != BChar)
			{
				list.Add(item);
			}
		}
		if (list.Count != 0)
		{
			BattleSystem.DelayInput(BattleSystem.instance.AllyTeam._ForceDraw(list.Random(BChar.GetRandomClass().Main)));
		}
		else
		{
			BattleSystem.instance.AllyTeam.Draw();
		}
	}
}
