namespace Enchent;

public class Enchent_magical : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.reg = 1f;
		PlusStat.cri = 3f;
	}
}
