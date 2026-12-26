using GameDataEditor;

public class B_SnowGiant_1_P : Buff, IP_Dead
{
	public void Dead()
	{
		BattleSystem.instance.StartCoroutine(BattleSystem.instance.NewEnemyAutoPos(GDEItemKeys.Enemy_S3_SnowGiant_2));
		BattleSystem.DelayInputAfter(B_SnowGiant_P.Del());
	}
}
