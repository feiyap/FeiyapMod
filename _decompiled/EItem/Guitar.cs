namespace EItem;

public class Guitar : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Heal = 15;
		PlusStat.dod = 8f;
		PlusStat.HIT_DEBUFF = 33f;
		PlusStat.RES_DEBUFF = 25f;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		try
		{
			if (BattleSystem.instance != null)
			{
				(BChar as BattleAlly).MyBasicSkill.buttonData.BasicOption = true;
			}
		}
		catch
		{
		}
	}
}
