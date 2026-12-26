using GameDataEditor;

public class P_S2_MainBoss_0 : Buff
{
	public P_S2_MainBoss_Left Lefthand;

	public P_S2_MainBoss_Right Righthand;

	public override void Init()
	{
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (HandCheck())
		{
			if ((Lefthand.Broken && Righthand.Broken) ? true : false)
			{
				PlusStat.def = 0f;
			}
			else
			{
				PlusStat.def = 80f;
			}
		}
	}

	public bool HandCheck()
	{
		if (Lefthand == null || Righthand == null)
		{
			foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
			{
				if (enemy.Info.KeyData == GDEItemKeys.Enemy_S2_MainBoss_0_Left)
				{
					Lefthand = enemy.BuffReturn(GDEItemKeys.Buff_B_S2_MainBoss_0_Left_P) as P_S2_MainBoss_Left;
				}
				if (enemy.Info.KeyData == GDEItemKeys.Enemy_S2_MainBoss_0_Right)
				{
					Righthand = enemy.BuffReturn(GDEItemKeys.Buff_B_S2_MainBoss_0_Right_P) as P_S2_MainBoss_Right;
				}
			}
		}
		if (Lefthand == null || Righthand == null)
		{
			return false;
		}
		return true;
	}
}
