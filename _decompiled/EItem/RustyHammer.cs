namespace EItem;

public class RustyHammer : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.PlusCriDmg = 35f;
		PlusStat.PlusCriHeal = 35f;
	}
}
