using GameDataEditor;

public class B_MBoss2_1_0_P : Buff, IP_TurnEnd
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 15 * (base.StackNum - 1);
	}

	public void TurnEnd()
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_MBoss2_1_0_P, BChar);
	}
}
