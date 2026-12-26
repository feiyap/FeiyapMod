using GameDataEditor;

namespace PItem;

public class P_Topaz : PassiveItemBase, IP_BuffAdd, IP_BattleEnd, IP_TurnEnd
{
	public bool Useed;

	public override void Init()
	{
		base.Init();
		MyItem.IsUseStack = true;
		OnePassive = true;
	}

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (!Useed)
		{
			if (!BuffTaker.Info.Ally && addedbuff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
			{
				MyItem.UseStackNum++;
			}
			if (MyItem.UseStackNum >= 2)
			{
				Useed = true;
				BattleSystem.instance.AllyTeam.AP++;
				ShinyEffect();
				MyItem.UseStackNum = 0;
				MyItem.Deactivateinbattle = true;
			}
		}
	}

	public void BattleEnd()
	{
		MyItem.UseStackNum = 0;
		Useed = false;
		MyItem.Deactivateinbattle = false;
	}

	public void TurnEnd()
	{
		Useed = false;
		MyItem.Deactivateinbattle = false;
	}
}
