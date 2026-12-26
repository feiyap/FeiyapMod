namespace EItem;

public class BibleRevisedEdition : EquipBase
{
	public override void Init()
	{
		PlusStat.cri = 10f;
		PlusPerStat.Heal = 10;
		PlusStat.HIT_DEBUFF = 15f;
		base.Init();
	}
}
