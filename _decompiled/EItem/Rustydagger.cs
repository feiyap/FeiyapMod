namespace EItem;

public class Rustydagger : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.PlusCriDmg = 30f;
		PlusStat.PlusCriHeal = 30f;
	}
}
