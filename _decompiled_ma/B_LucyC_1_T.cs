using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_LucyC_1_T : Buff, IP_TurnEnd, IP_TurnEndButtonEnemy
{
	public BattleChar MainTarget;

	public override string DescExtended()
	{
		string text = base.DescExtended().Replace("&a", ((int)(BChar.GetStat.atk * 0.7f)).ToString()).Replace("&b", ((int)(BChar.GetStat.atk * 1f)).ToString());
		if (BattleSystem.instance != null)
		{
			return text.Replace("&c", (BattleSystem.instance.AllyTeam.TurnUseWaitNum + BattleSystem.instance.AllyTeam.WaitCount).ToString());
		}
		return text.Replace("&c", "0");
	}

	public void TurnEnd()
	{
	}

	public IEnumerator Ienum()
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_LucyC_1_0, BChar, BChar.MyTeam);
		skill.isExcept = true;
		skill.FreeUse = true;
		skill.PlusHit = true;
		skill.NoAttackTimeWait = true;
		BChar.ParticleOut(skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
		yield return new WaitForSecondsRealtime(0.1f);
	}

	public void TurnEndButtonEnemy()
	{
		int num = BattleSystem.instance.AllyTeam.TurnUseWaitNum + BattleSystem.instance.AllyTeam.WaitCount;
		for (int i = 0; i < num; i++)
		{
			BattleSystem.DelayInputAfter(Ienum());
		}
		BattleSystem.DelayInputAfter(Ienum2());
	}

	public IEnumerator Ienum2()
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_LucyC_1_Last, BChar, BChar.MyTeam);
		skill.isExcept = true;
		skill.FreeUse = true;
		skill.PlusHit = true;
		BChar.ParticleOut(skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
		yield return new WaitForSecondsRealtime(0.2f);
	}
}
