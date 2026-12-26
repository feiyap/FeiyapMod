using GameDataEditor;

namespace EItem;

public class WaterMelon_SwimDLC : EquipBase, IP_Heal_User
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Heal = 20;
		PlusStat.def = 5f;
		PlusPerStat.MaxHP = 15;
	}

	public int Heal_User(BattleChar Target, int HealNum)
	{
		if (Target.Info.Ally)
		{
			Buff buff = BChar.BuffReturn(GDEItemKeys.Buff_B_WaterMelon_SwimDLC, BChar);
			if (buff == null)
			{
				buff = BChar.BuffAdd(GDEItemKeys.Buff_B_WaterMelon_SwimDLC, BChar);
			}
			if (buff is B_WaterMelon_SwimDLC)
			{
				(buff as B_WaterMelon_SwimDLC).Count += (int)((double)HealNum * 0.5);
			}
		}
		return 0;
	}
}
