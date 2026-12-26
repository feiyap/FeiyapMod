public class B_Sizz_1_S : Buff
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", BattleChar.CalculationResult(BChar.GetStat.atk, 45, 0).ToString());
	}
}
