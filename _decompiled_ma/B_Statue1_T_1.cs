public class B_Statue1_T_1 : Buff
{
	public override void Init()
	{
		PlusStat.dod = -5 * base.StackNum;
		base.Init();
	}

	public override void TurnUpdate()
	{
		base.TurnUpdate();
	}
}
