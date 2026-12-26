namespace EItem;

public class Tiara : EquipBase, IP_Heal_User
{
	public int Heal_User(BattleChar Target, int HealNum)
	{
		int result = 0;
		if (!Target.Dummy && !Target.IsDead && HealNum >= 1)
		{
			result = 4;
		}
		return result;
	}

	public override void Init()
	{
		base.Init();
		PlusStat.RES_CC = 10f;
		PlusStat.RES_DEBUFF = 10f;
		PlusStat.RES_DOT = 10f;
		PlusStat.maxhp = 4;
	}
}
