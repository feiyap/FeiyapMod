public class Extended_Sizz_1 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", BattleChar.CalculationResult(BChar.GetStat.atk, 40, 0).ToString());
	}
}
