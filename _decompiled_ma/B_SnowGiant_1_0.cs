using GameDataEditor;

public class B_SnowGiant_1_0 : Buff
{
	public override void Init()
	{
		base.Init();
		if (base.StackNum == 2)
		{
			BChar.Dead(notdeadeffect: true);
			BattleSystem.instance.StartCoroutine(BattleSystem.instance.NewEnemyAutoPos(GDEItemKeys.Enemy_S3_SnowGiant_0));
			BattleSystem.DelayInputAfter(B_SnowGiant_P.Del());
		}
	}
}
