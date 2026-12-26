using GameDataEditor;

namespace EItem;

public class Featheroflife : EquipBase, IP_DamageTake
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.MaxHP = -25;
		PlusStat.Strength = true;
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (resist || BChar.HP > 0 || Dmg < 1)
		{
			return;
		}
		BChar.BuffAdd(GDEItemKeys.Buff_B_Featheroflife, BChar);
		resist = true;
		for (int i = 0; i < BChar.Info.Equip.Count; i++)
		{
			if (BChar.Info.Equip[i] == MyItem)
			{
				BChar.Info.Equip[i] = null;
			}
		}
	}
}
