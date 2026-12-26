public class B_Witch_0_S_T : Buff
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = -15;
		PlusPerStat.MaxHP = -15;
		if (SaveManager.NowData.GameOptions.Difficulty != 2)
		{
			PlusStat.dod = -10f;
			PlusPerStat.MaxHP = -50;
		}
	}
}
