using System.Collections.Generic;
using GameDataEditor;

public class Common_Buff_Protection_Enemy : Buff, IP_Awake, IP_Targeted
{
	public void Awake()
	{
		foreach (BattleChar item in BChar.BattleInfo.GetGlobalChar())
		{
			if ((item.BuffFind(GDEItemKeys.Buff_B_Common_Protection_Enemy) || item.BuffFind(GDEItemKeys.Buff_B_Common_Protection_Enemy)) && item.BuffReturn(GDEItemKeys.Buff_B_Common_Protection_Enemy) != this && item.BuffReturn(GDEItemKeys.Buff_B_Common_Protection_Enemy).Usestate_L == base.Usestate_L)
			{
				item.BuffReturn(GDEItemKeys.Buff_B_Common_Protection_Enemy).SelfDestroy();
			}
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (base.Usestate_L != null && base.Usestate_L.IsDead)
		{
			SelfDestroy();
		}
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", base.Usestate_L.Info.Name);
	}

	public void Targeted(Skill SkillD, List<BattleChar> Targets)
	{
		if (SkillD.Master.Info.Ally == BChar.Info.Ally)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < Targets.Count; i++)
		{
			if (Targets[i] == base.Usestate_L)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return;
		}
		for (int j = 0; j < Targets.Count; j++)
		{
			if (Targets[j] == BChar)
			{
				Targets[j] = base.Usestate_L;
				EffectView.TextOutSimple(BChar, BuffData.Name);
			}
		}
	}
}
