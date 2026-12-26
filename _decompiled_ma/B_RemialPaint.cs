public class B_RemialPaint : Buff
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&b", ((int)((float)BChar.GetStat.maxhp * 0.2f)).ToString()).Replace("&a", ((int)((float)BChar.GetStat.maxhp * 0.2f)).ToString());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if ((float)BChar.HP > (float)BChar.GetStat.maxhp * 0.2f)
		{
			base.PlusDamageTick = (int)((float)BChar.GetStat.maxhp * 0.2f);
		}
		else
		{
			base.PlusDamageTick = 0;
		}
	}
}
