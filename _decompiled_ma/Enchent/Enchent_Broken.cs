namespace Enchent;

public class Enchent_Broken : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.reg = -1f;
	}
}
