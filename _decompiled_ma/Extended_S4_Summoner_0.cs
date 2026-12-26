using System.Collections.Generic;
using GameDataEditor;

public class Extended_S4_Summoner_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInput(BattleSystem.instance.NewEnemyAutoPos(GDEItemKeys.Enemy_S4_4thDochi));
		if (RandomManager.RandomPer(BChar.GetRandomClass().Main, 100, 50))
		{
			BattleSystem.DelayInput(BattleSystem.instance.NewEnemyAutoPos(GDEItemKeys.Enemy_S4_MagicDochi));
		}
		else
		{
			BattleSystem.DelayInput(BattleSystem.instance.NewEnemyAutoPos(GDEItemKeys.Enemy_S4_AngryDochi));
		}
	}
}
