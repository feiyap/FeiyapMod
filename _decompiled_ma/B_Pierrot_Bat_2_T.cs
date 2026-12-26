public class B_Pierrot_Bat_2_T : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.dod = -5 * base.StackNum;
	}
}
