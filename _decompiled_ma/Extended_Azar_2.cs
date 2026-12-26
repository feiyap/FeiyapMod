using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class Extended_Azar_2 : Skill_Extended
{
	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		int num = 0;
		int num2 = 0;
		List<Skill> list = new List<Skill>();
		list.AddRange(BChar.MyTeam.Skills);
		foreach (Skill item in list)
		{
			if (item.ExtendedFind("Azar_Ex_0") != null)
			{
				num++;
				item.ExtendedFind("Azar_Ex_0").SelfDestroy();
			}
			if (item.MySkill.UseAp == 0)
			{
				item.MyButton.UseWaste();
				num++;
				if (item.MySkill.KeyID == GDEItemKeys.Skill_S_Azar_P_0)
				{
					num2++;
				}
			}
		}
		BattleSystem.DelayInput(Wait());
		for (int i = 0; i < num; i++)
		{
			BattleSystem.DelayInput(Effect());
		}
		BattleSystem.instance.AllyTeam.Draw(num2);
	}

	public IEnumerator Effect()
	{
		for (int i = 0; i < BattleSystem.instance.EnemyList.Count; i++)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Azar_2_Plus, BChar, BChar.MyTeam);
			if (BattleSystem.instance.EnemyList.Count == 1)
			{
				skill.ExtendedAdd_Battle(new Extended_Cri100());
			}
			skill.NoAttackTimeWait = true;
			skill.PlusHit = true;
			BChar.ParticleOut(MySkill, skill, BattleSystem.instance.EnemyList[i]);
		}
		yield return new WaitForSeconds(0.1f);
	}

	public IEnumerator Wait()
	{
		yield return new WaitForSeconds(0.15f);
	}
}
