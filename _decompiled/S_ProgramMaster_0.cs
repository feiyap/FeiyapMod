using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_ProgramMaster_0 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		EnemyPreviewNoArrow = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<BattleChar> list = new List<BattleChar>();
		if (BattleSystem.instance.AllyList.Count == 2 || BattleSystem.instance.AllyList.Count == 3)
		{
			BattleSystem.DelayInput(Damage(Targets[0].MyLeftCharReturn()));
			BattleSystem.DelayInput(Damage(Targets[0].MyLeftCharReturn().MyLeftCharReturn()));
			return;
		}
		if (BattleSystem.instance.AllyList.Count >= 4)
		{
			list.Add(Targets[0].MyLeftCharReturn());
			list.Add(Targets[0].MyRightCharReturn());
		}
		List<Skill> list2 = new List<Skill>();
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_ProgramMaster_0_1, list[0], list[0].MyTeam);
		(skill.ExtendedFind("S_ProgramMaster_0_1") as S_ProgramMaster_0_1).Damage = (int)(BChar.GetStat.atk * 0.5f);
		list2.Add(skill);
		Skill skill2 = Skill.TempSkill(GDEItemKeys.Skill_S_ProgramMaster_0_2, list[1], list[1].MyTeam);
		(skill2.ExtendedFind("S_ProgramMaster_0_1") as S_ProgramMaster_0_1).Damage = (int)(BChar.GetStat.atk * 0.5f);
		list2.Add(skill2);
		BattleSystem.DelayInputAfter(BattleSystem.I_OtherSkillSelect(list2, Del, "", back: false, ManaView: false));
	}

	public IEnumerator Damage(BattleChar Target)
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_ProgramMaster_0_3, BChar, BChar.MyTeam);
		BChar.ParticleOut(skill, Target);
		yield return new WaitForSecondsRealtime(0.2f);
	}

	public void Del(SkillButton Mybutton)
	{
		BattleSystem.DelayInput(Damage(Mybutton.Myskill.Master));
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_ProgramMaster_0_1)
		{
			BattleSystem.DelayInput(Damage(Mybutton.Myskill.Master.MyLeftCharReturn()));
		}
		else
		{
			BattleSystem.DelayInput(Damage(Mybutton.Myskill.Master.MyRightCharReturn()));
		}
	}
}
