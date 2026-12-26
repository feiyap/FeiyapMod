public class B_LucyD_1 : Buff, IP_PlayerTurn_1, IP_DrawNumChange
{
	public void DrawNumChange(int DrawNum, out int OutNum)
	{
		OutNum = DrawNum + 1;
	}

	public override void Init()
	{
		base.Init();
		NoShowTimeNum_Tooltip = true;
	}

	public void Turn1()
	{
		SelfStackDestroy();
	}
}
