using System.Collections.Generic;
using GameDataEditor;

public class Extended_Joey_6 : Skill_Extended
{
	public override void SkillTargetSingle(List<Skill> Targets)
	{
		foreach (Skill Target in Targets)
		{
			if (BattleSystem.IsSelect(BattleSystem.instance.EnemyTeam.DummyChar, MySkill))
			{
				Target.ExtendedAdd_Battle(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Joey_Ex_1));
			}
			else if (BattleSystem.IsSelect(BattleSystem.instance.AllyTeam.DummyChar, MySkill))
			{
				Target.ExtendedAdd_Battle(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Joey_Ex_2));
			}
		}
	}
}
