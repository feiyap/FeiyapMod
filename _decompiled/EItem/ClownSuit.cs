using GameDataEditor;

namespace EItem;

public class ClownSuit : EquipBase, IP_PlayerTurn, IP_BattleEnd
{
	public void BattleEnd()
	{
		PlusPerStat.Damage = 0;
		PlusStat.def = 0f;
	}

	public override void Init()
	{
		base.Init();
		PlusStat.AggroPer = 25;
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum % 2 == 0)
		{
			BChar.BuffRemove(GDEItemKeys.Buff_B_ClownSuit_0);
			BChar.BuffAdd(GDEItemKeys.Buff_B_ClownSuit_1, BChar);
		}
		else
		{
			BChar.BuffRemove(GDEItemKeys.Buff_B_ClownSuit_1);
			BChar.BuffAdd(GDEItemKeys.Buff_B_ClownSuit_0, BChar);
		}
	}
}
