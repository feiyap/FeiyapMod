using GameDataEditor;

namespace EItem;

public class King_Armor : EquipBase, IP_PlayerTurn_1
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.MaxHP = 25;
		PlusStat.HIT_CC = 15f;
		PlusStat.HIT_DEBUFF = 15f;
		PlusStat.HIT_DOT = 15f;
		PlusStat.RES_CC = 15f;
		PlusStat.RES_DEBUFF = 15f;
		PlusStat.RES_DOT = 15f;
	}

	public void Turn1()
	{
		if (MyChar != null && MyChar.GetData.Role.Key == GDEItemKeys.CharRole_Role_Tank)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_KingEquip_0, BChar);
		}
	}
}
