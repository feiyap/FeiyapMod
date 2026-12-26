namespace PItem;

public class Twistedlight : PassiveItemBase, IP_BattleStart_Ones, IP_BattleEnd, IP_PainDeathEscape
{
	public void BattleStart(BattleSystem Ins)
	{
		MyItem.IsUseStack = true;
		MyItem.UseStackNum = 4;
	}

	public void BattleEnd()
	{
		MyItem.IsUseStack = false;
		MyItem.UseStackNum = 0;
	}

	public bool PainDeathEscape(BattleChar User, int Dmg, bool Cri, BattleChar Target)
	{
		foreach (IP_DeadResist item in Target.IReturn<IP_DeadResist>())
		{
			if (item != null && item.DeadResist())
			{
				return false;
			}
		}
		if (MyItem.UseStackNum <= 0)
		{
			return false;
		}
		ShinyEffect();
		MyItem.UseStackNum--;
		if (MyItem.UseStackNum <= 0)
		{
			MyItem.UseStackNum = 0;
			base.Deactiveitem = true;
		}
		return true;
	}
}
