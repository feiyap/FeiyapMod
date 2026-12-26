namespace Enchent;

public class Enchent_dealy : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.HIT_CC = 10f;
		PlusStat.HIT_DOT = 10f;
		PlusStat.HIT_DEBUFF = 10f;
	}
}
