using GameDataEditor;

namespace EItem;

public class RemialPaint : EquipBase, IP_BattleStart_Ones
{
	public void BattleStart(BattleSystem Ins)
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_RemialPaint, BChar);
	}

	public override void Init()
	{
		base.Init();
		PlusStat.DeadImmune = 40;
		PlusStat.atk = 2f;
		PlusStat.reg = 2f;
		PlusStat.HIT_DOT = 20f;
		PlusStat.HIT_DEBUFF = 20f;
	}

	public override void EquipPlusStat_Team(Character Char, ref Stat stat, ref PerStat perStat)
	{
		if (Char.GetData.Role.Key == GDEItemKeys.CharRole_Role_DPS)
		{
			stat.atk += 1f;
		}
		if (Char.GetData.Role.Key == GDEItemKeys.CharRole_Role_Support)
		{
			stat.reg += 1f;
		}
		if (Char.GetData.Role.Key == GDEItemKeys.CharRole_Role_Tank)
		{
			stat.def += 5f;
		}
	}
}
