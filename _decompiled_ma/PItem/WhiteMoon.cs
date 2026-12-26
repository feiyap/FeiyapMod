namespace PItem;

public class WhiteMoon : PassiveBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.HIT_CC = 15f;
		PlusStat.HIT_DEBUFF = 15f;
		PlusStat.HIT_DOT = 15f;
		PlusStat.hit = 3f;
	}
}
