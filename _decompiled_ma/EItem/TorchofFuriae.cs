namespace EItem;

public class TorchofFuriae : EquipBase
{
	public override void Init()
	{
		PlusPerStat.Heal = 30;
		PlusStat.cri = 3f;
		PlusPerStat.MaxHP = -25;
		base.Init();
	}
}
