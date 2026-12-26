using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_LBossFirst_Phase3_Summon_Revive : Buff, IP_SkillUseHand_Team, IP_SkillUse_BasicSkill
{
	public override void Init()
	{
		base.Init();
		PlusStat.Vanish = true;
		BattleSystem.DelayInputAfter(LastCheck());
	}

	public IEnumerator LastCheck()
	{
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_1)
			{
				yield break;
			}
		}
		for (int i = 0; i < BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Count; i++)
		{
			if (BattleSystem.instance.EnemyTeam.AliveChars_Vanish[i].Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_1_0)
			{
				BattleSystem.instance.EnemyTeam.AliveChars_Vanish[i].Dead();
			}
		}
	}

	public IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		BChar.Dead();
		if (!BattleEvent_LBFirst.StopBattle)
		{
			BattleSystem.DelayInputAfter(NowPosSummon());
		}
	}

	public IEnumerator NowPosSummon()
	{
		yield return new WaitForFixedUpdate();
		if (!BattleEvent_LBFirst.StopBattle)
		{
			yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.NewEnemy(GDEItemKeys.Enemy_LBossFirst_Summons_1, LBossFirst_Sword.SwordPosSet(GDEItemKeys.Enemy_LBossFirst_Summons_1), HalfHP));
		}
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (skill.MySkill.KeyID != GDEItemKeys.Skill_S_LBossFirst_Phase3_LastAttack)
		{
			if (base.StackNum >= 4)
			{
				BattleSystem.DelayInput(Del());
			}
			else
			{
				BChar.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_Revive, BChar);
			}
		}
	}

	public void HalfHP(BattleChar Input)
	{
		Input.HP /= 2;
		LBossFirst_Sword.PositionChange(Input);
	}

	public void SkillUseBasicSkill(Skill skill)
	{
		if (BattleEvent_LBFirst.StopBattle)
		{
			BChar.Dead();
		}
		else if (skill.MySkill.KeyID != GDEItemKeys.Skill_S_LBossFirst_Phase3_LastAttack)
		{
			if (base.StackNum >= 4)
			{
				BattleSystem.DelayInput(Del());
			}
			else
			{
				BChar.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_Revive, BChar);
			}
		}
	}
}
