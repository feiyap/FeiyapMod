namespace EItem;

public class HighPriestsLegacy : EquipBase, IP_BattleStart_Ones
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Heal = 12;
		PlusStat.hit = -5f;
		PlusStat.atk = -2f;
	}

	public override void FixedUpdate()
	{
		try
		{
			if (BattleSystem.instance != null && (BChar as BattleAlly).MyBasicSkill.buttonData.ExtendedFind("Extended_HighPriestsLagacy") == null)
			{
				(BChar as BattleAlly).MyBasicSkill.buttonData.ExtendedAdd_Battle(new Extended_HighPriestsLagacy());
			}
		}
		catch
		{
		}
	}

	public void BattleStart(BattleSystem Ins)
	{
		foreach (Skill item in Ins.AllyTeam.Skills_Deck)
		{
			if (item.Master == BChar)
			{
				item.ExtendedAdd_Battle(new Skill_Extended
				{
					Disposable = true
				});
			}
		}
	}
}
