using DarkTonic.MasterAudio;

namespace Potions;

public class Potion_heal : Potion_Idenfify
{
	public override bool Use(Character CharInfo)
	{
		MasterAudio.PlaySound("Potion");
		CharInfo.HealHP(12, view: true);
		FieldSystem.instance.FieldScript.Text_Potion_P(CharInfo);
		CharInfo.TextOut(MyItem.GetName);
		return true;
	}
}
