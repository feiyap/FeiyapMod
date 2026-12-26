using GameDataEditor;

namespace EItem;

public class GuardsCertificate : EquipBase, IP_BattleStart_Ones
{
	public void BattleStart(BattleSystem Ins)
	{
		foreach (BattleEnemy enemy in Ins.EnemyList)
		{
			enemy.BuffAdd(GDEItemKeys.Buff_B_Taunt, BChar, hide: false, 50);
		}
	}

	public override void Init()
	{
		base.Init();
		PlusStat.def = 15f;
		PlusStat.atk = 2f;
		PlusStat.HIT_CC = 20f;
		PlusStat.RES_CC = 20f;
	}
}
