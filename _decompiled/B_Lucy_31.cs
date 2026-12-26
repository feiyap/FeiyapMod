using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_Lucy_31 : Buff, IP_Draw
{
	private bool flag = true;

	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (!NotDraw && flag)
		{
			flag = false;
			SelfDestroy();
			if (Drawskill.AP > 0)
			{
				Input(Drawskill);
			}
			else
			{
				BattleSystem.DelayInputAfter(BattleSystem.instance.AllyTeam._Draw(1, Input));
			}
		}
		yield return null;
	}

	public void Input(Skill skill)
	{
		BattleSystem.DelayInputAfter(_Del(skill));
	}

	private IEnumerator _Del(Skill skill)
	{
		yield return new WaitForFixedUpdate();
		if (skill.AP > 0)
		{
			int num = skill.AP;
			if (num > 4)
			{
				num = 4;
			}
			for (int i = 0; i < num; i++)
			{
				BattleSystem.DelayInputAfter(Attacks());
			}
		}
	}

	public IEnumerator Attacks()
	{
		yield return new WaitForSecondsRealtime(0.2f);
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_31_SwimDLC_0, BChar, BChar.MyTeam);
		skill.PlusHit = true;
		skill.FreeUse = true;
		if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
		{
			BChar.ParticleOut(skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
		}
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.Heal(BattleSystem.instance.AllyTeam.LucyAlly, 5f, Cri: false);
		}
	}
}
