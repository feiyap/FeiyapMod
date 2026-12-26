public class B_PopcornGirl_3 : Buff, IP_TurnEnd
{
	public override void Init()
	{
		base.Init();
		NoShowTimeNum_Tooltip = true;
		BattleSystem.instance.AllyTeam.AP--;
	}

	public void TurnEnd()
	{
		SelfDestroy();
	}
}
