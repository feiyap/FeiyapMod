namespace EItem;

public class ArmletofGambler : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = -25;
		PlusPerStat.Heal = -25;
		PlusStat.cri = 50f;
		PlusStat.PlusCriDmg = 50f;
		PlusStat.PlusCriHeal = 50f;
	}
}
