using GameDataEditor;

namespace EItem;

public class King_Cape : EquipBase, IP_PlayerTurn_1
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Heal = 25;
		PlusStat.RES_CC = 15f;
		PlusStat.RES_DEBUFF = 15f;
		PlusStat.RES_DOT = 15f;
	}

	public void Turn1()
	{
		if (MyChar != null && MyChar.GetData.Role.Key == GDEItemKeys.CharRole_Role_Support)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_KingEquip_0, BChar);
		}
	}
}
