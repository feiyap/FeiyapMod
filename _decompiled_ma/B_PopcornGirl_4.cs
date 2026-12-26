public class B_PopcornGirl_4 : Buff, IP_TurnEnd
{
	public override void Init()
	{
		base.Init();
		NoShowTimeNum_Tooltip = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BChar is BattleAlly && (BChar as BattleAlly).MyBasicSkill.buttonData.ExtendedFind("Extended_PopcornGirl_4") == null)
		{
			(BChar as BattleAlly).MyBasicSkill.buttonData.ExtendedAdd_Battle(new Extended_PopcornGirl_4());
		}
	}

	public void TurnEnd()
	{
		SelfDestroy();
	}
}
