public class B_Witch_2_T : Buff
{
	public override void Init()
	{
		base.Init();
		if (SaveManager.NowData.GameOptions.Difficulty == 2)
		{
			PlusPerStat.Damage = -25 * base.StackNum;
			PlusPerStat.Heal = -25 * base.StackNum;
			PlusStat.dod = -5 * base.StackNum;
		}
		else
		{
			PlusPerStat.Damage = -10 * base.StackNum;
			PlusPerStat.Heal = -10 * base.StackNum;
		}
	}
}
