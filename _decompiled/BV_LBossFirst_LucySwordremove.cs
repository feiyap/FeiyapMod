public class BV_LBossFirst_LucySwordremove
{
	public int UseNum;

	public bool Talk;

	public BV_LBossFirst_LucySwordremove()
	{
		if (SaveManager.NowData.GameOptions.Difficulty == 2)
		{
			UseNum = 3;
		}
		else
		{
			UseNum = 4;
		}
	}
}
