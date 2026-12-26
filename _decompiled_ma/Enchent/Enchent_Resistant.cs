namespace Enchent;

public class Enchent_Resistant : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.DeadImmune = 15;
	}
}
