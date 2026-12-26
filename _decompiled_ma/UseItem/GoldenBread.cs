using DarkTonic.MasterAudio;
using GameDataEditor;

namespace UseItem;

public class GoldenBread : UseitemBase
{
	public override bool Use(Character CharInfo)
	{
		MasterAudio.PlaySound("Food Eat 02");
		PassiveEffect(CharInfo);
		Effect(CharInfo);
		return true;
	}

	public override void Effect(Character CharInfo)
	{
		base.Effect(CharInfo);
		if (CharInfo.Incapacitated)
		{
			CharInfo.Incapacitated = false;
			CharInfo.Hp = 0;
		}
		if (CharInfo.GetData.Key == GDEItemKeys.Character_Phoenix)
		{
			(CharInfo.Passive as P_Phoenix).Eat();
		}
		else
		{
			CharInfo.HealHP((int)Misc.PerToNum(CharInfo.get_stat.maxhp, 50f), view: true);
		}
	}
}
