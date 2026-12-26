namespace EItem;

public class Bellofsalvation : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.DeadImmune = 40;
		PlusStat.RES_CC = 20f;
		PlusStat.RES_DEBUFF = 20f;
		PlusStat.RES_DOT = 20f;
		PlusStat.HIT_CC = 20f;
		PlusStat.HIT_DEBUFF = 20f;
		PlusStat.HIT_DOT = 20f;
	}
}
