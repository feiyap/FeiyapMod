using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class Extended_Azar_3 : Skill_Extended
{
	private Skill illusionSkill = new Skill();

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", illusionSkill.TargetDamage.ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		int num = 0;
		foreach (Skill skill in BChar.MyTeam.Skills)
		{
			if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_Azar_P_0)
			{
				num++;
			}
			if (skill.ExtendedFind("Azar_Ex_0") != null)
			{
				num++;
			}
		}
		BattleSystem.DelayInput(Effect(Targets[0], num));
	}

	public override void Init()
	{
		base.Init();
		illusionSkill.Init(new GDESkillData(GDEItemKeys.Skill_S_Azar_3_Plus), BChar, BChar.MyTeam);
		illusionSkill.PlusHit = true;
	}

	public IEnumerator Effect(BattleChar Target, int Count)
	{
		yield return new WaitForSeconds(0.1f);
		for (int i = 0; i < Count; i++)
		{
			if (BattleSystem.instance.EnemyTeam.AliveChar_GetInstance().Count != 0)
			{
				Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Azar_3_Plus, BChar, BChar.MyTeam);
				skill.PlusHit = true;
				if (Target.IsDead && BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
				{
					BChar.ParticleOut(MySkill, skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
				}
				else
				{
					BChar.ParticleOut(MySkill, skill, Target);
				}
			}
			yield return new WaitForSeconds(0.07f);
		}
	}
}
