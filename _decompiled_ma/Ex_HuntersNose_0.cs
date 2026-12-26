public class Ex_HuntersNose_0 : BuffSkillExHand
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (MainBuff != null)
		{
			PlusSkillPerFinal.Damage = 10 * MainBuff.StackNum;
		}
	}

	public override string ExtendedDes()
	{
		return base.ExtendedDes().Replace("&a", (10 * MainBuff.StackNum).ToString());
	}
}
