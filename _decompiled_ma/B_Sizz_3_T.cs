public class B_Sizz_3_T : Buff, IP_TurnEnd
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)(base.Usestate_L.GetStat.reg * 0.25f) * base.StackNum).ToString());
	}

	public void TurnEnd()
	{
		BChar.Heal(base.Usestate_L, (int)(base.Usestate_L.GetStat.reg * 0.25f) * base.StackNum, Cri: false, Force: true);
	}
}
