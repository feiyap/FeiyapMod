using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class S_Leryn_7 : Skill_Extended
{
	private List<Skill> MySkills = new List<Skill>();

	private int WasteNum;

	private List<Skill> WasteSkills = new List<Skill>();

	private bool End;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("a&", ((int)BChar.GetStat.reg).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (BattleSystem.instance.AllyTeam.Skills.Count > 3)
		{
			BattleSystem.DelayInput(Co_SelectSkill());
		}
	}

	private IEnumerator Co_SelectSkill()
	{
		MySkills.Clear();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill != MySkill)
			{
				MySkills.Add(skill);
			}
		}
		if (MySkills.Count > 3)
		{
			WasteNum = MySkills.Count - 3;
		}
		if (WasteNum <= 0)
		{
			yield break;
		}
		if (WasteNum > 0)
		{
			for (int i = 0; i < WasteNum; i++)
			{
				yield return BattleSystem.I_OtherSkillSelect(MySkills, SkillButton, ScriptLocalization.System_SkillSelect.WasteSkill);
			}
			End = true;
		}
		for (int j = 0; j < WasteNum; j++)
		{
			BattleSystem.DelayInputAfter(Co_Damage());
		}
	}

	public IEnumerator Waste(SkillButton Mybutton)
	{
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i] == Mybutton.Myskill)
			{
				yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
				WasteSkills.Add(Mybutton.Myskill);
				break;
			}
		}
		yield return new WaitUntil(() => End);
		foreach (Skill wasteSkill in WasteSkills)
		{
			wasteSkill.Delete();
		}
	}

	public void SkillButton(SkillButton Mybutton)
	{
		MySkills.Remove(Mybutton.Myskill);
		WasteSkills.Add(Mybutton.Myskill);
		BattleSystem.DelayInput(Waste(Mybutton));
	}

	private IEnumerator Co_Damage()
	{
		if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Leryn_7_0, BChar);
			Skill_Extended skill_Extended = new Skill_Extended();
			skill_Extended.SkillBasePlus.Target_BaseDMG = (int)BChar.GetStat.reg - 1;
			skill.ExtendedAdd(skill_Extended);
			skill.PlusHit = true;
			BChar.ParticleOut(skill, BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main));
		}
		yield return new WaitForSecondsRealtime(0.15f);
		yield return null;
	}
}
