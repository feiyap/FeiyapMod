public class P_TrialofBrave_Enemy_summon_stageplus : Buff
{
	public override void Init()
	{
		base.Init();
		if (BattleSystem.instance.GetBattleValue<BV_TrialofBrave_summonTimes>() == null)
		{
			BattleSystem.instance.BattleValues.Add(new BV_TrialofBrave_summonTimes
			{
				summon_times = 0
			});
		}
		int summon_times = BattleSystem.instance.GetBattleValue<BV_TrialofBrave_summonTimes>().summon_times;
		if (PlayData.TSavedata.StageNum >= 2)
		{
			PlusPerStat.MaxHP = 25;
		}
		if (PlayData.TSavedata.StageNum >= 3)
		{
			PlusPerStat.MaxHP = 50;
		}
		if (PlayData.TSavedata.StageNum >= 4)
		{
			PlusPerStat.MaxHP = 65;
		}
		PlusPerStat.MaxHP += 20 * summon_times;
		BChar.Info.Hp += 999;
	}
}
