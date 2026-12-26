using System.Collections.Generic;
using GameDataEditor;

public class S_Momori_5 : Skill_Extended
{
	public override void SkillUseHand(BattleChar Target)
	{
		base.SkillUseHand(Target);
		List<S_Momori_P> list = new List<S_Momori_P>();
		bool flag = false;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (flag)
			{
				if (BattleSystem.instance.AllyTeam.Skills[i].MySkill.KeyID == GDEItemKeys.Skill_S_Momori_P)
				{
					list.Add(BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind("S_Momori_P") as S_Momori_P);
				}
				break;
			}
			if (BattleSystem.instance.AllyTeam.Skills[i] == MySkill)
			{
				flag = true;
			}
		}
		flag = false;
		for (int num = BattleSystem.instance.AllyTeam.Skills.Count - 1; num >= 0; num--)
		{
			if (flag)
			{
				if (BattleSystem.instance.AllyTeam.Skills[num].MySkill.KeyID == GDEItemKeys.Skill_S_Momori_P)
				{
					list.Add(BattleSystem.instance.AllyTeam.Skills[num].ExtendedFind("S_Momori_P") as S_Momori_P);
				}
				break;
			}
			if (BattleSystem.instance.AllyTeam.Skills[num] == MySkill)
			{
				flag = true;
			}
		}
		foreach (S_Momori_P item in list)
		{
			item.turn = true;
			item.SaveDMG /= 2;
		}
	}
}
