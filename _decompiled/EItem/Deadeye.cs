namespace EItem;

public class Deadeye : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.cri = 25f;
		PlusStat.PlusCriDmg = 25f;
		PlusStat.hit = 5f;
	}
}
