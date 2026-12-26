public class B_TrialofBrave_stageplus : Buff
{
	public override void Init()
	{
		base.Init();
		PlusStat.HideHP = true;
		PlusStat.atk = 0f;
		PlusStat.hit = 0f;
		PlusStat.RES_CC = 0f;
		PlusStat.RES_DEBUFF = 0f;
		PlusStat.RES_DOT = 0f;
		if (PlayData.TSavedata.StageNum >= 2)
		{
			PlusStat.atk += 3f;
			PlusStat.hit += 10f;
			PlusStat.RES_CC += 10f;
			PlusStat.RES_DEBUFF += 10f;
			PlusStat.RES_DOT += 10f;
		}
		if (PlayData.TSavedata.StageNum >= 3)
		{
			PlusStat.atk += 3f;
			PlusStat.hit += 10f;
			PlusStat.RES_CC += 15f;
			PlusStat.RES_DEBUFF += 10f;
			PlusStat.RES_DOT += 10f;
		}
		if (PlayData.TSavedata.StageNum >= 4)
		{
			PlusStat.atk += 4f;
			PlusStat.hit += 10f;
			PlusStat.RES_CC += 15f;
			PlusStat.RES_DEBUFF += 10f;
			PlusStat.RES_DOT += 10f;
		}
	}
}
