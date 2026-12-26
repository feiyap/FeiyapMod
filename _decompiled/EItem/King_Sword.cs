using GameDataEditor;

namespace EItem;

public class King_Sword : EquipBase, IP_PlayerTurn_1
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 25;
		PlusStat.HIT_CC = 15f;
		PlusStat.HIT_DEBUFF = 15f;
		PlusStat.HIT_DOT = 15f;
	}

	public void Turn1()
	{
		if (MyChar != null && MyChar.GetData.Role.Key == GDEItemKeys.CharRole_Role_DPS)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_KingEquip_0, BChar);
		}
	}
}
