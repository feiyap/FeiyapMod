using System.Collections;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

namespace PItem;

public class ReaperRoulette : PassiveItemBase, IP_NearDeath
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void NearDeath(BattleAlly Ally)
	{
		base.Stack++;
		if (base.Stack >= 2)
		{
			base.Stack = 0;
			BattleSystem.DelayInput(Del(Ally));
		}
	}

	private IEnumerator Del(BattleAlly Ally)
	{
		if (!Ally.NullCheck())
		{
			base.Stack++;
			ShinyEffect();
			if (RandomManager.RandomPer(Ally.GetRandomClass().Main, 100, 50))
			{
				GameObject gameObject = Misc.UIInst(Ally.BattleInfo.EffectViewOb);
				gameObject.transform.position = Ally.GetPos();
				gameObject.GetComponent<EffectView>().TextOut(Ally.Info.Ally, ScriptLocalization.System_Item.ReaperRoulette);
				PlayData.TSavedata._Gold += 100;
			}
			else
			{
				BattleSystem.instance.AllyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_ReaperRoulette, Ally);
			}
		}
		yield break;
	}
}
