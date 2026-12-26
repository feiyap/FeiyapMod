using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class P_Sizz : Passive_Char, IP_BattleStart_Ones, IP_PlayerTurn, IP_SkillUse_Team_Target
{
	public static int stack;

	public override void Init()
	{
		OnePassive = true;
		base.Init();
	}

	public void BattleStart(BattleSystem Ins)
	{
		foreach (BattleAlly ally in BChar.BattleInfo.AllyList)
		{
			if (ally.BuffFind(GDEItemKeys.Buff_P_Sizz_0))
			{
				return;
			}
		}
		SetEve(BChar);
	}

	public void SetEve(BattleChar ally)
	{
		if (!(BChar != null))
		{
			return;
		}
		int num = 0;
		bool flag = false;
		bool flag2 = false;
		if (ally.BuffFind(GDEItemKeys.Buff_B_Sizz_10_T))
		{
			flag2 = true;
		}
		foreach (BattleAlly ally2 in BattleSystem.instance.AllyList)
		{
			if (ally2.BuffFind(GDEItemKeys.Buff_B_Sizz_4_S))
			{
				flag = true;
			}
		}
		if (flag)
		{
			return;
		}
		if (!flag2)
		{
			foreach (BattleAlly ally3 in BChar.BattleInfo.AllyList)
			{
				if (ally3.BuffFind(GDEItemKeys.Buff_P_Sizz_0))
				{
					num = (ally3.BuffReturn(GDEItemKeys.Buff_P_Sizz_0) as P_Sizz_0).Stack;
					ally3.BuffRemove(GDEItemKeys.Buff_P_Sizz_0, ForceRemove: true);
					ally3.BuffDeleteCheck();
				}
			}
			P_Sizz_0 p_Sizz_ = ally.BuffAdd(GDEItemKeys.Buff_P_Sizz_0, BChar) as P_Sizz_0;
			if (num >= 1)
			{
				p_Sizz_.Stack++;
			}
		}
		else
		{
			if (stack < 2)
			{
				stack++;
			}
			if (ally.BuffFind(GDEItemKeys.Buff_B_Sizz_10_T) && ally.BuffFind(GDEItemKeys.Buff_P_Sizz_0))
			{
				ally.BuffRemove(GDEItemKeys.Buff_P_Sizz_0, ForceRemove: true);
			}
		}
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum == 1 || !(BChar != null) || BChar.BuffFind(GDEItemKeys.Buff_B_Sizz_4_S))
		{
			return;
		}
		bool flag = true;
		foreach (BattleAlly ally in BChar.BattleInfo.AllyList)
		{
			if (ally.BuffFind(GDEItemKeys.Buff_P_Sizz_0))
			{
				(ally.BuffReturn(GDEItemKeys.Buff_P_Sizz_0) as P_Sizz_0).AttackStack();
				(ally.BuffReturn(GDEItemKeys.Buff_P_Sizz_0) as P_Sizz_0).PlusDamageStack = 0;
				flag = false;
			}
		}
		if (!flag)
		{
			return;
		}
		foreach (BattleAlly ally2 in BChar.BattleInfo.AllyList)
		{
			if (ally2.BuffFind(GDEItemKeys.Buff_B_Sizz_10_T))
			{
				(ally2.BuffReturn(GDEItemKeys.Buff_B_Sizz_10_T) as B_Sizz_10).AttackStack();
				(ally2.BuffReturn(GDEItemKeys.Buff_B_Sizz_10_T) as B_Sizz_10).PlusDamageStack = 0;
				break;
			}
		}
	}

	public void SkillUseTeam_Target(Skill skill, List<BattleChar> Targets)
	{
		if (BChar != null && Targets != null && !BChar.BuffFind(GDEItemKeys.Buff_B_Sizz_4_S) && Targets.Count == 1 && Targets[0].Info.Ally == BChar.Info.Ally)
		{
			BattleSystem.DelayInput(Delay(Targets[0]));
		}
	}

	public IEnumerator Delay(BattleChar Target)
	{
		SetEve(Target);
		yield return null;
	}
}
