namespace EItem;

public class AmuletofStability : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.maxhp = 5;
		PlusStat.atk = 1f;
		PlusStat.reg = 2f;
		PlusStat.AggroPer = -25;
	}
}
