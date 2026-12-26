using System.Collections.Generic;
using GameDataEditor;

public class S_GuitarList_0 : Skill_Extended
{
	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingleAfter(SkillD, Targets);
		BattleChar battleChar = null;
		do
		{
			battleChar = BattleSystem.instance.EnemyList.Random(BChar.GetRandomClass().Main);
			if (BattleSystem.instance.EnemyList.Count <= 1)
			{
				battleChar = BChar;
				break;
			}
		}
		while (BChar == battleChar);
		battleChar.BuffAdd(GDEItemKeys.Buff_B_GuitarList_1, BChar);
		battleChar.BuffAdd(GDEItemKeys.Buff_B_Armor_P_1, BChar);
	}
}
