namespace EItem;

public class BlackMoonSword : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.cri = 66f;
		PlusStat.hit = 3f;
	}
}
