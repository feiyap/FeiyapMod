public class S_ProgramMaster_0_1 : Skill_Extended
{
	public int Damage;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", Damage.ToString());
	}
}
