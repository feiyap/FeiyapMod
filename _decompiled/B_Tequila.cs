public class B_Tequila : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.RES_CC = 300f;
		PlusStat.RES_DEBUFF = 300f;
		PlusStat.RES_DOT = 300f;
	}
}
