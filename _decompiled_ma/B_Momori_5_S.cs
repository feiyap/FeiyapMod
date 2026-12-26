using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_Momori_5_S : Buff, IP_SkillUseHand_Team
{
	private int PlusNum;

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)(BChar.GetStat.atk * 0.85f)).ToString()).Replace("&b", PlusNum.ToString());
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_Momori_P)
		{
			PlusNum += 2;
		}
		if (skill.UsedApNum < 1)
		{
			return;
		}
		BattleChar target = null;
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			if (aliveChar.BuffFind(GDEItemKeys.Buff_B_Momori_5_T))
			{
				aliveChar.BuffRemove(GDEItemKeys.Buff_B_Momori_5_T, ForceRemove: true);
				target = aliveChar;
				break;
			}
		}
		bool flag = false;
		for (int i = 0; i < PlusNum + skill.UsedApNum; i++)
		{
			BattleSystem.DelayInput(Attacks(target, flag));
			flag = !flag;
		}
		SelfDestroy();
	}

	public IEnumerator Attacks(BattleChar Target, bool Two)
	{
		yield return new WaitForSecondsRealtime(0.2f);
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Momori_5_0, BChar, BChar.MyTeam);
		skill.PlusHit = true;
		if (Two)
		{
			skill.UseOtherParticle_Path = skill.MySkill.SubParticle_Path[0];
		}
		if (Target != null && !Target.IsDead)
		{
			BChar.ParticleOut(skill, Target);
		}
		else if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
		{
			BChar.ParticleOut(skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
		}
	}
}
