using GameDataEditor;

public class B_TW_Blue_R2_S : Buff, IP_BuffRemove
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", BattleChar.CalculationResult(BChar.GetStat.reg, 66, 0).ToString());
	}

	public void BuffRemove(BattleChar buffMaster, Buff buff)
	{
		if (buffMaster.Info.Ally && buff.BuffData.Key == GDEItemKeys.Buff_B_TW_Blue_2_T)
		{
			buffMaster.Heal(BChar, BChar.GetStat.reg, 66, 0, (int)BChar.GetStat.cri);
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}
}
