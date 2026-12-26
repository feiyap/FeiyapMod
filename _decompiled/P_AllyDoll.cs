using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using UnityEngine;

public class P_AllyDoll : Passive_Char, IP_DeadResist, IP_PlayerTurn, IP_SomeOneDead
{
	private int num;

	private List<string> NoCheckList = new List<string>
	{
		GDEItemKeys.Character_AllyDoll,
		GDEItemKeys.Character_Phoenix
	};

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public bool DeadResist()
	{
		return true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		num++;
		if (num == 4)
		{
			BChar.Recovery = BChar.GetStat.maxhp;
			num = 0;
		}
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
		BChar.Recovery = BChar.GetStat.maxhp;
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum == 1)
		{
			BChar.Recovery = BChar.GetStat.maxhp;
			BChar.HP = BChar.GetStat.maxhp;
		}
		BattleSystem.DelayInputAfter(Del());
	}

	public void SomeOneDead(BattleChar DeadChar)
	{
		if (DeadChar.Info.Ally)
		{
			BattleSystem.DelayInputAfter(Del());
		}
	}

	private IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		if (!BattleSystem.instance.AllyTeam.AliveChars_Vanish.Any((BattleChar x) => !NoCheckList.Contains(x.Info.KeyData)))
		{
			BChar.IsDead = true;
		}
	}
}
