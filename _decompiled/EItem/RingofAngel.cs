namespace EItem;

public class RingofAngel : EquipBase
{
	public override void Init()
	{
		PlusStat.atk = 2f;
		PlusStat.maxhp = 4;
		PlusStat.reg = 2f;
		PlusStat.RES_DOT = 55f;
		PlusStat.RES_CC = 55f;
		PlusStat.RES_DEBUFF = 55f;
		base.Init();
	}
}
