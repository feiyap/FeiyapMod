using GameDataEditor;

public class P_DorchiX_Sword : Buff, IP_DeadAfter
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BChar.GetBuffs(BattleChar.GETBUFFTYPE.CC, IsDisable: false).Count != 0)
		{
			BChar.Dead();
			DeadAfter();
		}
	}

	public void DeadAfter()
	{
		bool flag = false;
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy != BChar && enemy.Info.KeyData == GDEItemKeys.Enemy_S1_BossDorchiX_Sword && !enemy.IsDead)
			{
				flag = true;
			}
		}
		if (flag)
		{
			return;
		}
		foreach (BattleEnemy enemy2 in BattleSystem.instance.EnemyList)
		{
			if (enemy2.Info.KeyData == GDEItemKeys.Enemy_S1_BossDorchiX)
			{
				enemy2.BuffRemove(GDEItemKeys.Buff_B_DorchiX_Barrier, ForceRemove: true);
				break;
			}
		}
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			ally.BuffRemove(GDEItemKeys.Buff_B_DorchiX_0_T, ForceRemove: true);
		}
	}
}
