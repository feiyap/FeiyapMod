public class BV_S2_Mainboss_1_Lucy_0
{
	public int UseNum;

	public bool Talk;

	public BV_S2_Mainboss_1_Lucy_0()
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
