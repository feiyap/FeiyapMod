using GameDataEditor;

namespace EItem;

public class Tequila : EquipBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		PlusStat.maxhp = 7;
		PlusStat.dod = -7f;
		PlusStat.def = 10f;
		PlusStat.cri = -5f;
		PlusStat.HIT_CC = 10f;
		PlusStat.HIT_DEBUFF = 10f;
		PlusStat.HIT_DOT = 10f;
		PlusPerStat.Damage = 10;
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum == 1)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_Tequila, BChar);
		}
	}
}
