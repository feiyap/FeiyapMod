using System.Collections.Generic;
using GameDataEditor;

public class Skill_Momori : Skill_Extended
{
	public List<S_Momori_P> GetMomoriPskill()
	{
		List<Skill> list = new List<Skill>();
		if (BattleSystem.instance == null)
		{
			return new List<S_Momori_P>();
		}
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_Momori_P)
			{
				list.Add(skill);
			}
		}
		List<S_Momori_P> list2 = new List<S_Momori_P>();
		foreach (Skill item in list)
		{
			S_Momori_P s_Momori_P = (S_Momori_P)item.ExtendedFind("S_Momori_P");
			if (s_Momori_P != null)
			{
				list2.Add(s_Momori_P);
			}
		}
		return list2;
	}

	public int GetMomoriPDamage()
	{
		int num = 0;
		foreach (S_Momori_P item in GetMomoriPskill())
		{
			num += item.SaveDMG;
		}
		return num;
	}
}
