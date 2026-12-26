namespace PItem;

public class BlackMoon : PassiveBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.RES_CC = 15f;
		PlusStat.RES_DEBUFF = 15f;
		PlusStat.RES_DOT = 15f;
		PlusStat.dod = 3f;
	}
}
