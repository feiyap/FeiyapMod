using GameDataEditor;
using UnityEngine;

public class B_TrialofBrave : Buff, IP_DamageTake, IP_PlayerTurn
{
	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		BChar.Info.Hp = BChar.GetStat.maxhp - 5;
	}

	public void Turn()
	{
		if (BattleSystem.instance.EnemyTeam.AliveChars.Find((BattleChar bc) => bc.Info.KeyData == GDEItemKeys.Enemy_TrialofBrave_Enemy_summon) == null)
		{
			BattleSystem.instance.CreatEnemy(GDEItemKeys.Enemy_TrialofBrave_Enemy_summon, new Vector3(-5.5f, 2.55f, -3.24f), CustomPos: true);
			BattleSystem.instance.EnemyTeam.UpdateEnemyList();
		}
	}
}
