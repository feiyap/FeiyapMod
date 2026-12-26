namespace AItem;

public class LucysNecklace4 : UseitemBase
{
	public override bool Use(Character CharInfo)
	{
		if (CharInfo.Incapacitated)
		{
			Effect(CharInfo);
			PassiveEffect(CharInfo);
			return true;
		}
		return false;
	}

	public override void Effect(Character CharInfo)
	{
		CharInfo.Incapacitated = false;
		if (CharInfo.Hp <= 0)
		{
			CharInfo.Hp = 0;
		}
		CharInfo.HealHP((int)Misc.PerToNum(CharInfo.get_stat.maxhp, 50f), view: true);
	}
}
