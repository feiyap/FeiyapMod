namespace EItem;

public class BlackSpikedArmor : EquipBase, IP_DamageTake
{
	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (BattleSystem.instance.EnemyTeam.AliveChars.Count > 0)
		{
			BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main).Damage(BChar, Dmg / 2, Cri: false, Pain: true);
		}
	}

	public override void Init()
	{
		PlusPerStat.MaxHP = 40;
		PlusStat.RES_CC = 20f;
		PlusStat.RES_DEBUFF = 20f;
		PlusStat.RES_DOT = 20f;
		base.Init();
	}
}
