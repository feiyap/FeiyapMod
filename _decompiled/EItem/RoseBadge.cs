namespace EItem;

public class RoseBadge : EquipBase
{
	public override void Init()
	{
		PlusStat.cri = 4f;
		PlusStat.HIT_DOT = 15f;
		base.Init();
	}
}
