namespace EItem;

public class ThrowingDagger : EquipBase
{
	public override void Init()
	{
		PlusPerStat.Damage = 10;
		PlusStat.cri = 6f;
		PlusStat.HIT_DOT = 10f;
		PlusStat.HIT_DEBUFF = 10f;
		base.Init();
	}
}
