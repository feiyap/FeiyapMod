using DarkTonic.MasterAudio;

namespace UseItem;

public class RerollBox_SR : UseitemBase
{
	public override bool Use(Character CharInfo)
	{
		MasterAudio.PlaySound("UseScroll");
		SR_AllRandom.ChangeEquipAndSkill(CharInfo);
		return true;
	}
}
