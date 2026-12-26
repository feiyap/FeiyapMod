public class B_PharosDPS_T_0 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.hit = 3f;
		if (SaveManager.Difficalty == 2)
		{
			PlusPerStat.Damage = 40;
		}
		else
		{
			PlusPerStat.Damage = 20;
		}
	}
}
