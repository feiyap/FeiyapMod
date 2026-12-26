namespace EItem;

public class SceptreofLife : EquipBase
{
	public override void Init()
	{
		PlusPerStat.Heal = 20;
		PlusStat.RES_DOT = 20f;
		PlusStat.RES_CC = -10f;
		base.Init();
	}
}
