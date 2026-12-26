public class B_Mement_5 : Buff
{
	public override void Init()
	{
		base.Init();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BChar is BattleAlly && (BChar as BattleAlly).MyBasicSkill.buttonData.ExtendedFind("B_Mement_5_Cri") == null)
		{
			(BChar as BattleAlly).MyBasicSkill.buttonData.ExtendedAdd(new B_Mement_5_Cri());
		}
	}
}
