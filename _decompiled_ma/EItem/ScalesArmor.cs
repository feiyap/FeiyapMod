using GameDataEditor;

namespace EItem;

public class ScalesArmor : EquipBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		PlusStat.dod = -5f;
		PlusStat.cri = 17f;
	}

	public void Turn()
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_ScalesArmor, BChar);
	}
}
