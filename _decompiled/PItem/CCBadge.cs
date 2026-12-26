using System.Collections;
using GameDataEditor;
using UnityEngine;

namespace PItem;

public class CCBadge : PassiveItemBase, IP_BuffRemove, IP_PlayerTurn
{
	private bool UseEffect;

	public void BuffRemove(BattleChar buffMaster, Buff buff)
	{
		if (buffMaster.Info.Ally && !UseEffect && buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
		{
			UseEffect = true;
			BattleSystem.DelayInput(Effect());
		}
	}

	public IEnumerator Effect()
	{
		yield return new WaitForSecondsRealtime(0.2f);
		ShinyEffect();
		if (RandomManager.RandomPer(BattleRandom.PassiveItem, 100, 50))
		{
			BattleSystem.instance.AllyTeam.AP++;
		}
		else
		{
			BattleSystem.instance.AllyTeam.Draw();
		}
		base.Deactiveitem = true;
	}

	public void Turn()
	{
		UseEffect = false;
		base.Deactiveitem = false;
	}
}
