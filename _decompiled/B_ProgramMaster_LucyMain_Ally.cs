using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class B_ProgramMaster_LucyMain_Ally : Buff, IP_LastbossDeathDamage
{
	public int LastbossDeathDamage(int Dmg, bool Resist)
	{
		if (Dmg <= 0 || Resist)
		{
			return 0;
		}
		foreach (IP_DeadResist item in BChar.IReturn<IP_DeadResist>())
		{
			if (item != null && item.DeadResist())
			{
				return Dmg;
			}
		}
		if (BChar.BuffFind(GDEItemKeys.Buff_B_Neardeath))
		{
			if (RandomManager.RandomPer(BChar.GetRandomClass().DeadImmune, 100, BChar.GetStat.DeadImmune))
			{
				GameObject gameObject = Misc.UIInst(BChar.BattleInfo.EffectViewOb);
				gameObject.transform.position = BChar.GetPos();
				gameObject.GetComponent<EffectView>().HeldOut(ally: true);
				return 0;
			}
			List<BattleChar> list = new List<BattleChar>();
			for (int i = 0; i < BattleSystem.instance.AllyList.Count; i++)
			{
				if (BattleSystem.instance.AllyList[i].Info.KeyData != GDEItemKeys.Character_Phoenix && !BattleSystem.instance.AllyList[i].BuffFind(GDEItemKeys.Buff_B_Neardeath))
				{
					list.Add(BattleSystem.instance.AllyList[i]);
				}
			}
			if (list.Count == 0)
			{
				foreach (BattleAlly ally in BattleSystem.instance.AllyList)
				{
					if (ally != BChar && ally.Info.KeyData != GDEItemKeys.Character_Phoenix)
					{
						ally.Dead();
					}
				}
				return Dmg;
			}
			if (BattleSystem.instance.AllyTeam.LucyChar.BuffFind(GDEItemKeys.Buff_B_BloodyMist_ShareDamage))
			{
				BChar.Recovery = 1;
			}
			BattleSystem.DelayInput(ShareDamage(Dmg, list));
			return 0;
		}
		return Dmg;
	}

	public virtual IEnumerator ShareDamage(int dmg, List<BattleChar> AllyList)
	{
		yield return new WaitForSecondsRealtime(0.2f);
		int num = dmg / AllyList.Count;
		if (num == 0)
		{
			num = 1;
		}
		foreach (BattleChar Ally in AllyList)
		{
			GameObject gameObject = Misc.UIInst(BChar.BattleInfo.EffectViewOb);
			gameObject.transform.position = Ally.GetPos();
			gameObject.GetComponent<EffectView>().TextOut(Ally.Info.Ally, ScriptLocalization.UI.PainShare);
			Ally.Damage(BattleSystem.instance.DummyChar, num, Cri: false, Pain: true);
		}
	}
}
