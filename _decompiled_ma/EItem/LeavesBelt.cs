namespace EItem;

public class LeavesBelt : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.HEALTaken = 33f;
		PlusStat.spd = 1;
	}
}
