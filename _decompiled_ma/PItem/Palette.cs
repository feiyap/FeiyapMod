using GameDataEditor;

namespace PItem;

public class Palette : PassiveItemBase, IP_BuffAddAfter
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
	{
		if (!BuffTaker.Info.Ally && addedbuff.BuffData.Debuff && (addedbuff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff || addedbuff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT) && stackBuff.RemainTime != 0 && stackBuff.RemainTime >= 2)
		{
			stackBuff.RemainTime++;
			ShinyEffect();
		}
	}
}
