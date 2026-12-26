using System.Collections.Generic;
using I2.Loc;

public class Extended_MBoss2_0_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		((BChar as BattleEnemy).Ai as AI_MBoss2_0_0).Ready++;
		BattleSystem.DelayInput(BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, ScriptLocalization.CharText_Enemy.Tank));
	}
}
