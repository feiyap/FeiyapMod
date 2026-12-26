public class S_Lucy_24_0 : Skill_Extended
{
	public int Mana;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", Mana.ToString());
	}
}
