public class S_LBossFirst_2_Plus : Skill_Extended
{
	public BattleChar Char;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", Char.GetStat.atk.ToString());
	}
}
