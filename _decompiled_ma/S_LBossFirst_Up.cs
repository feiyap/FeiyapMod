using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_LBossFirst_Up : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		list.AddRange(BattleSystem.instance.AllyTeam.Skills);
		if (list.Count != 0)
		{
			BattleSystem.DelayInput(Delay());
		}
		int num = list.Count - 1;
		while (num > 0)
		{
			BattleSystem.DelayInput(Damage(list[num].Master));
			list[num].Delete();
			if (!(list[num].MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_Block))
			{
				num--;
				continue;
			}
			break;
		}
	}

	public IEnumerator Delay()
	{
		yield return new WaitForSeconds(0.6f);
	}

	public IEnumerator Damage(BattleChar Hit)
	{
		if (!Hit.IsDead)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_Cut_Plushit, BChar, BChar.MyTeam);
			skill.PlusHit = true;
			skill.NoAttackTimeWait = true;
			if (Hit.IsLucyNoC)
			{
				Hit.ParticleOut(skill, BattleSystem.instance.AllyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
			}
			else
			{
				Hit.ParticleOut(skill, Hit);
			}
			yield return new WaitForSeconds(0.07f);
		}
	}
}
