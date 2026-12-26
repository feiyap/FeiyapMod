namespace EItem;

public class HandPrintofGrimReaper : EquipBase
{
	public override void Init()
	{
		PlusStat.atk = 1f;
		PlusStat.PlusCriDmg = 80f;
		PlusStat.cri = 5f;
		base.Init();
	}
}
