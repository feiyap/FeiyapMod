namespace EItem;

public class GhostBadge : EquipBase
{
	public override void Init()
	{
		PlusStat.dod = 5f;
		PlusStat.RES_CC = 20f;
		base.Init();
	}
}
