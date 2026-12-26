using System.Collections.Generic;

public class S_Sniper_0 : Skill_Extended, IP_TargetAI
{
	public List<BattleChar> TargetAI(BattleEnemy MyBchar)
	{
		return new List<BattleChar> { BattleSystem.instance.AllyTeam.FindChar_LowHP() };
	}
}
