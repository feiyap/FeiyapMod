namespace Enchent;

public class Enchent_Impeccable : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.RES_CC = 10f;
		PlusStat.RES_DEBUFF = 10f;
		PlusStat.RES_DOT = 10f;
	}
}
