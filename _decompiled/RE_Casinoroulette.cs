using I2.Loc;

public class RE_Casinoroulette : RandomEventBaseScript
{
	public override void UseButton1()
	{
		base.UseButton1();
		if (PlayData.Gold >= 300)
		{
			PlayData.Gold -= 300;
			UIManager.InstantiateActiveAddressable(UIManager.inst.AR_RouletteUI, AddressableLoadManager.ManageType.Battle).GetComponent<UI_MiniGame_Roulette>().Init();
			ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
			EventDisable();
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.NeedGold);
		}
	}
}
