public class StageRewardAnalysis
{
	public float Key;

	public float Gold;

	public float Heal;

	public float Soul;

	public float Equip;

	public static StageRewardAnalysis operator +(StageRewardAnalysis a, StageRewardAnalysis b)
	{
		a.Key += b.Key;
		a.Gold += b.Gold;
		a.Heal += b.Heal;
		a.Soul += b.Soul;
		a.Equip += b.Equip;
		return a;
	}

	public static StageRewardAnalysis operator -(StageRewardAnalysis a, StageRewardAnalysis b)
	{
		a.Key -= b.Key;
		a.Gold -= b.Gold;
		a.Heal -= b.Heal;
		a.Soul -= b.Soul;
		a.Equip -= b.Equip;
		return a;
	}

	public static StageRewardAnalysis operator /(StageRewardAnalysis a, int num)
	{
		a.Key /= num;
		a.Gold /= num;
		a.Heal /= num;
		a.Soul /= num;
		a.Equip /= num;
		return a;
	}
}
