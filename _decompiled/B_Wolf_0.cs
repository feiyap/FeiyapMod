public class B_Wolf_0 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.RES_CC = -5 * base.StackNum;
		PlusStat.RES_DEBUFF = -5 * base.StackNum;
		PlusStat.RES_DOT = -5 * base.StackNum;
	}
}
