public class B_Control_8 : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.crihit = 20;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if ((int)BChar.GetStat.RES_CC >= 1)
		{
			PlusStat.CRIGetDMG = (int)BChar.GetStat.RES_CC;
			if (PlusStat.CRIGetDMG >= 150)
			{
				PlusStat.CRIGetDMG = 150;
			}
		}
	}
}
