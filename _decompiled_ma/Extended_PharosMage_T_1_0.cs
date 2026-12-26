public class Extended_PharosMage_T_1_0 : Skill_Extended
{
	public override void Init()
	{
		MySkill.NoExchange = true;
		MySkill.Counting += 2;
	}
}
