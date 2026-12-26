namespace UseItem;

public class Dinner : UseitemBase
{
	public override bool Use()
	{
		foreach (Character item in PlayData.TSavedata.Party)
		{
			item.HealHP((int)Misc.PerToNum(item.get_stat.maxhp, 60f), view: true);
		}
		return true;
	}
}
