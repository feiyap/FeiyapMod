namespace EItem;

public class CeremonialGloves : EquipBase
{
	public override void Init()
	{
		PlusPerStat.MaxHP = -15;
		PlusPerStat.Heal = 20;
		base.Init();
	}
}
