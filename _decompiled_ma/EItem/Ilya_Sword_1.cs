namespace EItem;

public class Ilya_Sword_1 : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.atk = 1f;
		PlusStat.hit = 10f;
		PlusStat.HIT_DEBUFF = 20f;
		PlusStat.HIT_DOT = 20f;
		PlusStat.HIT_CC = 20f;
	}
}
