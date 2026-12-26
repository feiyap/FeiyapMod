public class B_Joey_T_7 : Buff
{
	public override void Init()
	{
		PlusStat.RES_CC = 20 * base.StackNum;
		PlusStat.RES_DEBUFF = 20 * base.StackNum;
		PlusStat.RES_DOT = 20 * base.StackNum;
		base.Init();
	}
}
