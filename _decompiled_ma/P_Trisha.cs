using System.Collections;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class P_Trisha : Passive_Char, IP_SkillUseHand_Team
{
	public bool IsShadow
	{
		get
		{
			if (BChar != null)
			{
				return BChar.BuffFind(GDEItemKeys.Buff_B_Trisha_P_0);
			}
			return false;
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void TrishaPassive(Skill skill)
	{
		if (skill.Master == BChar)
		{
			TrishaPassive(BChar);
		}
	}

	public static void TrishaPassive(BattleChar Trisha)
	{
		if (!Trisha.BuffFind(GDEItemKeys.Buff_B_Trisha_P_0) && Trisha.BuffReturn(GDEItemKeys.Buff_B_Trisha_P_1) != null && Trisha.BuffReturn(GDEItemKeys.Buff_B_Trisha_P_1).StackNum >= 4)
		{
			Trisha.BuffReturn(GDEItemKeys.Buff_B_Trisha_P_1).SelfDestroy();
			TrishaPassiveOn(Trisha);
		}
		else
		{
			Trisha.BuffAdd(GDEItemKeys.Buff_B_Trisha_P_1, Trisha);
		}
	}

	public void SKillUseHand_Team(Skill skill)
	{
		TrishaPassive(skill);
	}

	public static void TrishaPassiveOn(BattleChar Trisha)
	{
		switch (Random.Range(0, 3))
		{
		case 0:
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(Trisha.GetTopPos(), ScriptLocalization.CharText_Trisha.Passive_0));
			break;
		case 1:
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(Trisha.GetTopPos(), ScriptLocalization.CharText_Trisha.Passive_1));
			break;
		case 2:
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(Trisha.GetTopPos(), ScriptLocalization.CharText_Trisha.Passive_2));
			break;
		}
		BattleSystem.DelayInputAfter(Del(Trisha));
	}

	private static IEnumerator Del(BattleChar Trisha)
	{
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			ally.BuffAdd(GDEItemKeys.Buff_B_Trisha_P_0, Trisha);
		}
		yield break;
	}
}
