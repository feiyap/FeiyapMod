using GameDataEditor;

namespace EItem;

public class LucysHat_CasinoDLC : EquipBase, IP_BuffAdd
{
	public override void Init()
	{
		PlusPerStat.Damage = 10;
		PlusPerStat.Heal = 10;
		PlusPerStat.MaxHP = 10;
		base.Init();
		OnePassive = true;
	}

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (!BuffTaker.NullCheck() && !BuffTaker.NullCheck() && addedbuff.BuffData.Debuff && !BuffTaker.Info.Ally && BuffUser.Info.Ally && BuffUser != BChar && !BChar.BuffFind(GDEItemKeys.Buff_B_LucysHat_CasinoDLC))
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_LucysHat_CasinoDLC, BChar);
		}
	}
}
