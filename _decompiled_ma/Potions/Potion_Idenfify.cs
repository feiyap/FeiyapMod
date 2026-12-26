using DarkTonic.MasterAudio;
using I2.Loc;

namespace Potions;

public class Potion_Idenfify : UseitemBase
{
	public int Res = 120;

	public override bool Use(Character CharInfo)
	{
		MasterAudio.PlaySound("Potion");
		if (PlayData.TSavedata.IdentifyItems.Find((string a) => a == MyItem.itemkey) == null)
		{
			PlayData.TSavedata.IdentifyItems.Add(MyItem.itemkey);
		}
		return true;
	}

	public void ResTextout(Character CharInfo)
	{
		CharInfo.TextOut(ScriptLocalization.UI_Field.PotionResist);
	}
}
