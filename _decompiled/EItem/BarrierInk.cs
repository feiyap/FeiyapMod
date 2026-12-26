using GameDataEditor;

namespace EItem;

public class BarrierInk : EquipBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		PlusStat.atk = 2f;
		PlusStat.reg = 2f;
		PlusStat.maxhp = 5;
	}

	public void Turn()
	{
		if (BChar.HP > 0 && BattleSystem.instance.TurnNum == 1)
		{
			int dmg = (int)((float)BChar.GetStat.maxhp * 0.5f);
			BChar.Damage(BattleSystem.instance.DummyChar, dmg, Cri: false, Pain: true);
			BChar.BuffAdd(GDEItemKeys.Buff_B_BarrierInk, BattleSystem.instance.DummyChar);
		}
	}
}
