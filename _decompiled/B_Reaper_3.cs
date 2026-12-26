using GameDataEditor;

public class B_Reaper_3 : Buff, IP_TurnEnd
{
	private int Turnnum;

	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = -30 + (base.StackNum - 1) * 15;
		PlusPerStat.MaxHP = -10;
	}

	public void TurnEnd()
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_Reaper_3, BChar);
	}
}
