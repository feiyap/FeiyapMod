namespace EItem;

public class IceSnack_SwimDLC : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusStat.atk = 1f;
		PlusStat.reg = 1f;
		PlusStat.hit = 1f;
		PlusStat.cri = 1f;
		PlusStat.maxhp = 1;
		PlusStat.dod = 1f;
		PlusStat.def = 1f;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		int num = BattleSystem.instance?.AllyTeam?.Skills?.Count ?? 0;
		PlusPerStat.Damage = 3 * num;
		PlusPerStat.Heal = 3 * num;
	}
}
