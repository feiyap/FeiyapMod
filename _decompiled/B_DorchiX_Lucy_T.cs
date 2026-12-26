public class B_DorchiX_Lucy_T : Buff
{
	public override string DescExtended()
	{
		if (BattleSystem.instance.GetBattleValue<BV_DorchiX_Lucy>() == null)
		{
			return base.DescExtended();
		}
		return base.DescExtended().Replace("&a", BattleSystem.instance.GetBattleValue<BV_DorchiX_Lucy>().UseNum.ToString());
	}
}
