namespace Enchent;

public class CurseEn_Rapid : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.DeadImmune = 25;
		PlusStat.dod = 10f;
	}
}
