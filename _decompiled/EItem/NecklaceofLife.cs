namespace EItem;

public class NecklaceofLife : EquipBase
{
	public override void Init()
	{
		PlusPerStat.MaxHP = 20;
		PlusStat.hit = 5f;
		base.Init();
	}
}
