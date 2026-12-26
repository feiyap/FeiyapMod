public class S_Outlaw_2 : Skill_Extended
{
	public Skill Temps;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", Temps.TargetDamage.ToString()).Replace("&b", ((int)(Temps.Master.GetStat.atk * 0.37f)).ToString());
	}
}
