using GameDataEditor;

namespace EItem;

public class WaterHose_SwimDLC : EquipBase, IP_EnemyAwake
{
	public void EnemyAwake(BattleChar Enemy)
	{
		Enemy.BuffAdd(GDEItemKeys.Buff_B_WaterHose_SwimDLC, BChar);
	}

	public override void Init()
	{
		base.Init();
		PlusStat.atk = 2f;
		PlusStat.reg = 2f;
		PlusStat.HIT_DEBUFF = 20f;
	}
}
