namespace PItem;

public class RainbowBrush : PassiveItemBase, IP_BuffAddAfter
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
	{
		if (BuffTaker.Info.Ally && !addedbuff.BuffData.Debuff && stackBuff.RemainTime != 0 && stackBuff.RemainTime >= 2)
		{
			stackBuff.RemainTime++;
			ShinyEffect();
		}
	}
}
