namespace EItem;

public class CrossBrooch : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.def = 10f;
		PlusStat.cri = 35f;
		PlusStat.PlusCriDmg = -66f;
		PlusStat.RES_DEBUFF = 20f;
	}
}
