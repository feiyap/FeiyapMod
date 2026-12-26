using System.Collections;
using DarkTonic.MasterAudio;
using I2.Loc;
using UnityEngine;

public class RE_GachaShop : RandomEventBaseScript
{
	public override void UseButton1()
	{
		base.UseButton1();
		if (PlayData.Gold >= 400)
		{
			PlayData.Gold -= 400;
			FieldSystem.DelayInput(Del());
			EventDisable(base.Orderstrings[0]);
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[1].transform, ScriptLocalization.UI_RandomEventUI.NeedGold);
		}
	}

	private IEnumerator Del()
	{
		MasterAudio.PlaySound("VendingMachineHandle");
		yield return new WaitForSecondsRealtime(1.2f);
		MasterAudio.PlaySound("VendingMachineDispense");
		InventoryManager.Reward(PlayData.GetPassiveRandom());
	}
}
