namespace EItem;

public class Arrowofangel : EquipBase
{
	public override void Init()
	{
		PlusStat.atk = 4f;
		PlusStat.hit = 5f;
		PlusStat.HIT_CC = 15f;
		PlusStat.HIT_DEBUFF = 35f;
		PlusStat.IgnoreTaunt = true;
		base.Init();
	}
}
