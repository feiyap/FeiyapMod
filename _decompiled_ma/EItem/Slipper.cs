namespace EItem;

public class Slipper : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.spd = 1;
		PlusStat.dod = 5f;
	}
}
