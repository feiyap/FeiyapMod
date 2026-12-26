using System.Collections.Generic;
using GameDataEditor;

public class S_Momori_6 : Skill_Momori
{
	public override void SkillUseHand(BattleChar Target)
	{
		base.SkillUseHand(Target);
		bool flag = false;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (flag)
			{
				if (BattleSystem.instance.AllyTeam.Skills[i].MySkill.KeyID == GDEItemKeys.Skill_S_Momori_P)
				{
					BattleSystem.instance.AllyTeam.Draw();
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
					BattleSystem.instance.AllyTeam.Draw();
				}
				break;
			}
			if (BattleSystem.instance.AllyTeam.Skills[num] == MySkill)
			{
				flag = true;
			}
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (S_Momori_P item in GetMomoriPskill())
		{
			if (!item.S_Momori_6effect)
			{
				item.S_Momori_6effect = true;
				item.MySkill.AutoDelete++;
				item.turn = true;
			}
		}
	}
}
