public class S_Phoenix_9 : Skill_Extended
{
	public override bool Terms()
	{
		if (MySkill.FreeUse)
		{
			return true;
		}
		if (BattleSystem.instance != null && BattleSystem.instance.BattleLogs.getLastSkill(isHandLogs: true, OnlyThisTurn: true, (BattleLog log) => log.isUsedinHand, (Skill skill) => !skill.FreeUse && !skill.PlusHit) != null)
		{
			return false;
		}
		return base.Terms();
	}
}
