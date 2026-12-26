namespace EItem;

public class BastardSword : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 17;
		PlusStat.HEALTaken = -20f;
	}
}
