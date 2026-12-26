using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillEn_Lian_1 : Skill_Extended, IP_TargetedAlly
{
	private bool flag2;

	public override void Init()
	{
		Counting = 2;
		CountingExtedned = true;
	}

	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP <= 2 && MainSkill.IsDamage)
		{
			return true;
		}
		return false;
	}

	public override void SkillUseHand(BattleChar Target)
	{
		flag2 = false;
	}

	public IEnumerator WeakEnd(Skill Tempskill)
	{
		Tempskill.ExtendedFind("Lian_Ex_CounterEnemy").SelfDestroy();
		yield return null;
	}

	public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
	{
		if (!this.flag2)
		{
			foreach (CastingSkill castSkill in BattleSystem.instance.CastSkills)
			{
				if (!(MySkill.CharinfoSkilldata == castSkill.skill.CharinfoSkilldata) || !(castSkill.Target == Attacker))
				{
					continue;
				}
				Debug.Log(castSkill.skill.MySkill.KeyID);
				BChar.BuffAdd("B_Lian_P_0_NoApBonus_Ver", BChar, hide: true);
				skill.ExtendedAdd(new Lian_Ex_CounterEnemy());
				BattleSystem.DelayInputAfter(WeakEnd(skill));
				bool flag = false;
				this.flag2 = true;
				for (int i = 0; i < SaveTargets.Count; i++)
				{
					if (SaveTargets[i] == BChar)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					continue;
				}
				for (int j = 0; j < SaveTargets.Count; j++)
				{
					if (SaveTargets[j] != BChar)
					{
						SaveTargets[j] = BChar;
						return null;
					}
				}
			}
			foreach (CastingSkill item in BattleSystem.instance.SaveSkill)
			{
				if (!(MySkill.CharinfoSkilldata == item.skill.CharinfoSkilldata) || !(item.Target == Attacker))
				{
					continue;
				}
				BChar.BuffAdd("B_Lian_P_0_NoApBonus_Ver", BChar, hide: true);
				skill.ExtendedAdd(new Lian_Ex_CounterEnemy());
				BattleSystem.DelayInputAfter(WeakEnd(skill));
				bool flag2 = false;
				this.flag2 = true;
				for (int k = 0; k < SaveTargets.Count; k++)
				{
					if (SaveTargets[k] == BChar)
					{
						flag2 = true;
						break;
					}
				}
				if (flag2)
				{
					continue;
				}
				for (int l = 0; l < SaveTargets.Count; l++)
				{
					if (SaveTargets[l] != BChar)
					{
						SaveTargets[l] = BChar;
						return null;
					}
				}
			}
		}
		return null;
	}
}
