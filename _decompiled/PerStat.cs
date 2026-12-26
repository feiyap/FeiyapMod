public struct PerStat
{
	public int Damage;

	public int Heal;

	public int MaxHP;

	public static PerStat operator +(PerStat A, PerStat B)
	{
		PerStat result = A;
		result.Damage += B.Damage;
		result.Heal += B.Heal;
		result.MaxHP += B.MaxHP;
		return result;
	}

	public static PerStat operator -(PerStat A, PerStat B)
	{
		PerStat result = A;
		result.Damage -= B.Damage;
		result.Heal -= B.Heal;
		result.MaxHP -= B.MaxHP;
		return result;
	}

	public static PerStat Statmultiplication(PerStat A, float Num)
	{
		PerStat result = A;
		result.Damage = (int)((float)result.Damage * Num);
		result.Heal = (int)((float)result.Heal * Num);
		result.MaxHP = (int)((float)result.MaxHP * Num);
		return result;
	}

	public void Init()
	{
		Damage = 0;
		Heal = 0;
		MaxHP = 0;
	}
}
