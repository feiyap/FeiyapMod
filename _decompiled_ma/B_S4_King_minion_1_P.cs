using System.Collections.Generic;

public class B_S4_King_minion_1_P : Buff, IP_Dead, IP_DamageTake
{
	public BattleChar LastHit;

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (User != null && !User.Dummy && Dmg >= 1)
		{
			LastHit = User;
		}
	}

	public void Dead()
	{
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i].Master == LastHit)
			{
				list.Add(BattleSystem.instance.AllyTeam.Skills[i]);
			}
		}
		foreach (Skill item in list)
		{
			item.Delete();
		}
	}
}
