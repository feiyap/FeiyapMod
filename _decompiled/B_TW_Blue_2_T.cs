using GameDataEditor;

public class B_TW_Blue_2_T : Buff, IP_BuffAdd
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&b", ((int)(base.Usestate_F.GetStat.reg * 1.2f)).ToString()).Replace("&a", ((int)(base.Usestate_F.GetStat.reg * 0.3f)).ToString());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!DestroyBuff && (float)BarrierHP >= base.Usestate_F.GetStat.reg * 1.2f)
		{
			BarrierHP = (int)(base.Usestate_F.GetStat.reg * 1.2f);
		}
	}

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (!BuffTaker.Info.Ally)
		{
			if (addedbuff.BuffData.Debuff)
			{
				BarrierHP += (int)(base.Usestate_F.GetStat.reg * 0.3f);
			}
			if (addedbuff.BuffData.Key == GDEItemKeys.Buff_B_TW_Red_3_T)
			{
				PlusStat.CRIGetDMG = -35;
			}
		}
	}
}
