namespace PItem;

public class MindsEye : PassiveBase, IP_EnemyHitNumChange
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", "94");
	}

	public void EnemyHitNumChange(BattleChar User, BattleChar Taker, Skill Skilldata, bool view, ref float HitPer)
	{
		if (HitPer > 90f)
		{
			HitPer = 90f;
		}
	}

	public override void Init()
	{
		base.Init();
		PlusStat.HitMaximum = true;
	}
}
