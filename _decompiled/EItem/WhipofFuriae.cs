namespace EItem;

public class WhipofFuriae : EquipBase
{
	public override void Init()
	{
		PlusPerStat.Damage = 40;
		PlusStat.HIT_DOT = 20f;
		PlusPerStat.MaxHP = -25;
		base.Init();
	}
}
