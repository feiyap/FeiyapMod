using System.Collections.Generic;
using GameDataEditor;

public class AI_S4_MagicDochi : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		return BChar.Skills[0];
	}

	public override List<BattleChar> TargetSelect(Skill SelectedSkill)
	{
		if (SelectedSkill.MySkill.KeyID == GDEItemKeys.Skill_S_S4_MagicDochi_0)
		{
			List<BattleChar> list = new List<BattleChar>();
			foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
			{
				if (!enemy.BuffFind(GDEItemKeys.Buff_B_Armor_P_1))
				{
					list.Add(enemy);
				}
			}
			if (list.Count != 0)
			{
				return new List<BattleChar> { list.Random(BChar.GetRandomClass().SkillSelect) };
			}
		}
		return base.TargetSelect(SelectedSkill);
	}
}
