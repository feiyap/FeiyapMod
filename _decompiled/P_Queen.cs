using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class P_Queen : Passive_Char, IP_EnemyNewTurn
{
	private List<BattleEnemy> TempEnemyList = new List<BattleEnemy>();

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public IEnumerator Delay(Skill Temp, BattleChar bchar)
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Queen_P, BChar, BChar.MyTeam);
		skill.PlusHit = true;
		skill.FreeUse = true;
		BChar.ParticleOut(skill, bchar);
		yield return new WaitForSecondsRealtime(0.5f);
	}

	public void EnemyNewTurn()
	{
		List<BattleEnemy> list = new List<BattleEnemy>();
		foreach (BattleChar j in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			foreach (CastingSkill item in (j as BattleEnemy).SkillQueue)
			{
				if (item.CastSpeed == 0 && list.Find((BattleEnemy a) => a == j) == null)
				{
					list.Add(j as BattleEnemy);
				}
			}
		}
		if (list.Count != 0)
		{
			List<Skill> list2 = new List<Skill>();
			TempEnemyList.Clear();
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Queen_P, BChar, BChar.MyTeam);
			skill.FreeUse = true;
			list2.Add(skill);
			list2.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Queen_P_0, BChar, BChar.MyTeam));
			TempEnemyList.AddRange(list);
			BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list2, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false));
		}
	}

	public void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Queen_P)
		{
			BattleSystem.DelayInput(Delay(Mybutton.Myskill, TempEnemyList.Random(BChar.GetRandomClass().Main)));
		}
	}
}
