using GameDataEditor;

namespace EItem;

public class LastStand : EquipBase, IP_HPChange
{
	public void HPChange(BattleChar Char, bool Healed)
	{
		if (Char.HP > 0)
		{
			return;
		}
		Char.BuffAdd(GDEItemKeys.Buff_B_LastStand, Char);
		Char.IsDead = false;
		for (int i = 0; i < Char.Info.Equip.Count; i++)
		{
			if (Char.Info.Equip[i] == MyItem)
			{
				Char.Info.Equip[i] = null;
			}
		}
		Char.Info.ForceGetStat();
		Char.Heal(Char, Char.Info.get_stat.maxhp, Cri: true);
	}

	public override void Init()
	{
		base.Init();
		PlusPerStat.MaxHP = 75;
	}
}
