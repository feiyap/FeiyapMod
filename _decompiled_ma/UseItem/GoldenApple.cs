using DarkTonic.MasterAudio;

namespace UseItem;

public class GoldenApple : UseitemBase
{
	public override bool Use(Character CharInfo)
	{
		MasterAudio.PlaySound("Food Eat 02");
		CharInfo.HealHP(25, view: true);
		return true;
	}
}
