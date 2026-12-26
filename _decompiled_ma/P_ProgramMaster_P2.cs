using GameDataEditor;

public class P_ProgramMaster_P2 : Buff, IP_TurnEnd
{
	public void TurnEnd()
	{
		BChar.BuffAdd(GDEItemKeys.Buff_P_ProgramMaster_P2, BChar);
	}

	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.atk = base.StackNum;
		if (base.StackNum >= 10)
		{
			PlusStat.cri = 50f;
		}
	}
}
