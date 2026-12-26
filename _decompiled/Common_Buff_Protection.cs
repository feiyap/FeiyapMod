using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class Common_Buff_Protection : Buff, IP_Awake, IP_TargetedAlly
{
	public void Awake()
	{
		foreach (BattleChar item in BChar.BattleInfo.GetGlobalChar())
		{
			if ((item.BuffFind(GDEItemKeys.Buff_B_Common_Protection) || item.BuffFind(GDEItemKeys.Buff_B_Common_Protection)) && item.BuffReturn(GDEItemKeys.Buff_B_Common_Protection) != this && item.BuffReturn(GDEItemKeys.Buff_B_Common_Protection).Usestate_L == base.Usestate_L)
			{
				item.BuffReturn(GDEItemKeys.Buff_B_Common_Protection).SelfDestroy();
			}
		}
		if (base.Usestate_L.BuffFind(GDEItemKeys.Buff_B_Common_Protection))
		{
			base.Usestate_L.BuffRemove(GDEItemKeys.Buff_B_Common_Protection);
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (base.Usestate_L != null)
		{
			if (base.Usestate_L.IsDead)
			{
				SelfDestroy();
				return;
			}
			PlusStat.Strength = base.Usestate_L.GetStat.Strength;
			PlusStat.def = base.Usestate_L.GetStat.def;
		}
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", base.Usestate_L.Info.Name);
	}

	public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
	{
		bool flag = false;
		for (int i = 0; i < SaveTargets.Count; i++)
		{
			if (SaveTargets[i] == base.Usestate_L)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			for (int j = 0; j < SaveTargets.Count; j++)
			{
				if (SaveTargets[j] == BChar)
				{
					SaveTargets[j] = base.Usestate_L;
					EffectView.TextOutSimple(BChar, BuffData.Name);
					return null;
				}
			}
		}
		return null;
	}
}
