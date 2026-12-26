using GameDataEditor;

public class B_GuitarList_P_0 : Buff
{
	public string UseBuff;

	public override void FixedUpdate()
	{
		foreach (BattleEnemy enemy in BChar.BattleInfo.EnemyList)
		{
			if (enemy != BChar && !enemy.BuffFind(UseBuff))
			{
				enemy.BuffAdd(UseBuff, BChar);
			}
		}
	}

	public override void Init()
	{
		UseBuff = GDEItemKeys.Buff_B_GuitarList_P_1;
	}
}
