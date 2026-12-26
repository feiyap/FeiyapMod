using System.Collections.Generic;

public class S_LBossFirst_Phase3_0 : Skill_Extended, IP_TargetAI
{
	public override void Init()
	{
		base.Init();
		EnemyTargetAIOnly = true;
	}

	public List<BattleChar> TargetAI(BattleEnemy MyBchar)
	{
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
		if (BattleSystem.instance.AllyTeam.AliveChars.Count >= 2 && BattleSystem.instance.AllyTeam.Skills.Count != 0 && !BattleSystem.instance.AllyTeam.Skills[0].Master.IsLucy)
		{
			list.Remove(BattleSystem.instance.AllyTeam.Skills[0].Master);
		}
		return list;
	}
}
