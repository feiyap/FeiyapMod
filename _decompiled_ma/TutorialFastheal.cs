using System.Collections.Generic;

public class TutorialFastheal : Skill_Extended
{
	public override bool TargetSelectExcept(BattleChar ExceptTarget)
	{
		Queue_TutorialBattle1 queue_TutorialBattle = BattleSystem.instance.BattleExtended[0] as Queue_TutorialBattle1;
		if (queue_TutorialBattle.Fasthealflag == 0 && (ExceptTarget == BattleSystem.instance.AllyTeam.AliveChars[1] || ExceptTarget == BattleSystem.instance.AllyTeam.AliveChars[2]))
		{
			return true;
		}
		if (queue_TutorialBattle.Fasthealflag == 1 && (ExceptTarget == BattleSystem.instance.AllyTeam.AliveChars[0] || ExceptTarget == BattleSystem.instance.AllyTeam.AliveChars[2]))
		{
			return true;
		}
		return base.TargetSelectExcept(ExceptTarget);
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		(BattleSystem.instance.BattleExtended[0] as Queue_TutorialBattle1).Fasthealflag = 1;
	}
}
