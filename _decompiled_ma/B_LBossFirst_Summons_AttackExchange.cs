using System.Collections.Generic;

public class B_LBossFirst_Summons_AttackExchange : Buff, IP_SkillUse_User
{
	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		List<Skill> list = new List<Skill>();
		int num = 0;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (num >= 2)
			{
				break;
			}
			list.Add(BattleSystem.instance.AllyTeam.Skills[i]);
			num++;
		}
		for (int j = 0; j < list.Count; j++)
		{
			list[j].Delete();
		}
		BattleSystem.instance.AllyTeam.Draw(2);
	}
}
