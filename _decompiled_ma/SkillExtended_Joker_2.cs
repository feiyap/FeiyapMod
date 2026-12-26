using System.Collections.Generic;
using GameDataEditor;

public class SkillExtended_Joker_2 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInput(BattleSystem.instance.NewEnemyAutoPos(GDEItemKeys.Enemy_S2_Pierrot_Bat));
	}
}
