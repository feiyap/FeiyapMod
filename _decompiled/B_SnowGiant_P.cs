using System.Collections;
using GameDataEditor;

public class B_SnowGiant_P : Buff, IP_Dead
{
	public void Dead()
	{
		BattleSystem.instance.StartCoroutine(BattleSystem.instance.NewEnemyAutoPos(GDEItemKeys.Enemy_S3_SnowGiant_1));
		BattleSystem.DelayInputAfter(Del());
	}

	public static IEnumerator Del()
	{
		BattleSystem.instance.AutoPosCalculate(0);
		yield break;
	}
}
