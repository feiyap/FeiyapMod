using GameDataEditor;

namespace EItem;

public class DochiHat : EquipBase, IP_Heal_User
{
	public int Heal_User(BattleChar Target, int HealNum)
	{
		if (HealNum >= 1)
		{
			Target.BuffAdd(GDEItemKeys.Buff_B_DochiHat, BChar);
		}
		return 0;
	}

	public override void Init()
	{
		base.Init();
		PlusPerStat.Heal = 10;
	}
}
