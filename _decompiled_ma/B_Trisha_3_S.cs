public class B_Trisha_3_S : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.crihit = 10 * base.StackNum;
	}
}
