public class B_Witch_1_S_T : Buff
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = base.StackNum * 40;
		PlusStat.DMGTaken = base.StackNum * 30;
		if (SaveManager.NowData.GameOptions.Difficulty == 2)
		{
			PlusStat.dod = base.StackNum * 8;
		}
	}
}
