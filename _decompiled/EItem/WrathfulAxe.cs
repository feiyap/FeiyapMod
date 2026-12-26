namespace EItem;

public class WrathfulAxe : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 28;
		PlusStat.spd = -2;
	}
}
