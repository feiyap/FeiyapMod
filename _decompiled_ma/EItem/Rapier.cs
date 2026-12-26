namespace EItem;

public class Rapier : EquipBase
{
	public override void Init()
	{
		PlusStat.cri = 5f;
		PlusPerStat.Damage = 10;
		PlusStat.spd = 1;
		base.Init();
	}
}
