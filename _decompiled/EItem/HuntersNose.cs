using GameDataEditor;

namespace EItem;

public class HuntersNose : EquipBase, IP_Healed
{
	public void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)
	{
		if (HealedChar == BChar)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_HuntersNose_0, BChar);
		}
	}

	public override void Init()
	{
		PlusStat.hit = 4f;
		PlusStat.cri = 4f;
		PlusStat.RES_CC = 33f;
		base.Init();
	}
}
