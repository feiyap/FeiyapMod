namespace EItem;

public class LostofDecedent : EquipBase, IP_DamageTake, IP_HPChange
{
	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (Cri)
		{
			PlusStat.Strength = true;
			BChar.Info.ForceGetStat();
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
		PlusStat.Strength = false;
		BChar.Info.ForceGetStat();
	}

	public override void Init()
	{
		PlusPerStat.MaxHP = 55;
		PlusStat.def = 10f;
		PlusStat.crihit = 50;
		PlusStat.RES_CC = 50f;
		base.Init();
	}
}
