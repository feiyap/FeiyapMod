using System.Collections.Generic;
using GameDataEditor;

public class B_LBossFirst_Phase3_Summon_T_Shield_T : Buff, IP_PlayerTurn
{
	public void Turn()
	{
		List<BattleChar> list = new List<BattleChar>();
		for (int i = 0; i < BattleSystem.instance.EnemyTeam.AliveChars.Count; i++)
		{
			if (BattleSystem.instance.EnemyTeam.AliveChars[i].Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_1 && !BattleSystem.instance.EnemyTeam.AliveChars[i].BuffFind(GDEItemKeys.Buff_B_Armor_P_1))
			{
				list.Add(BattleSystem.instance.EnemyTeam.AliveChars[i]);
			}
		}
		if (list.Count != 0)
		{
			list.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_Armor_P_1, BChar);
		}
	}
}
