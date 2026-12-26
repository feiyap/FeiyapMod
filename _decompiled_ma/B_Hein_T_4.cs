public class B_Hein_T_4 : Buff
{
	public override void Init()
	{
		PlusStat.spd = -1;
		PlusStat.dod = -10 * base.StackNum;
		PlusStat.crihit = 15 * base.StackNum;
		PlusStat.def = -10 * base.StackNum;
		base.Init();
	}
}
