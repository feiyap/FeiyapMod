public class B_Mement_0_S : Buff
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BChar is BattleAlly && (BChar as BattleAlly).MyBasicSkill.buttonData.ExtendedFind("B_Mement_0_S_Ex") == null)
		{
			(BChar as BattleAlly).MyBasicSkill.buttonData.ExtendedAdd(new B_Mement_0_S_Ex());
		}
	}
}
