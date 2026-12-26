namespace EItem;

public class TargetBadge : EquipBase
{
	public override void Init()
	{
		PlusStat.hit = 6f;
		PlusStat.RES_DEBUFF = 20f;
		base.Init();
	}
}
