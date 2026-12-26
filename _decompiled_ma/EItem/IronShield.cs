namespace EItem;

public class IronShield : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.crihit = -20;
		PlusStat.def = 15f;
		PlusStat.cri = -6f;
	}
}
