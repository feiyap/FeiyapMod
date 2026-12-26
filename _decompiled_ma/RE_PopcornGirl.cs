public class RE_PopcornGirl : RandomEventBaseScript
{
	public override bool SpacialApp()
	{
		if (SaveManager.NowData.GameOptions.CasualMode || SaveManager.Difficalty == 0)
		{
			return false;
		}
		return true;
	}

	public override void UseButton1()
	{
		if (PlayData.TSavedata.GetCustomValue<PlayDataCV_PopcornGirl>() == null)
		{
			PlayData.TSavedata.AddCustomValue(new PlayDataCV_PopcornGirl
			{
				MapKey = PlayData.TSavedata.NowStageMapKey
			});
		}
		ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
		EventDisable();
	}
}
