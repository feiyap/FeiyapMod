using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class S_Lucy_29 : Skill_Extended
{
	private int num;

	private int left_times;

	private List<Skill> used_list = new List<Skill>();

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		left_times = 2;
		Effect();
	}

	private void Effect()
	{
		num = 2;
		BattleSystem.DelayInput(Del());
	}

	private IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		if (num > 0)
		{
			BattleSystem.instance.AllyTeam.Draw(drawuse);
		}
		else if (used_list.Count > 0 && left_times > 0)
		{
			yield return Del1();
		}
	}

	public void drawuse(Skill skill)
	{
		used_list.Add(skill);
		BattleTeam.SkillRandomUse(BChar, skill);
		num--;
		BattleSystem.DelayInput(Del());
	}

	private IEnumerator Del1()
	{
		yield return new WaitForFixedUpdate();
		List<Skill> list = new List<Skill>();
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_29_0, MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_29_1, MySkill.Master, MySkill.Master.MyTeam));
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del2, ScriptLocalization.System_SkillSelect.EffectSelect + " " + string.Format(ScriptLocalization.System_SkillSelect.RemainCount, left_times.ToString()), back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	private void Del2(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_29_0)
		{
			int i;
			for (i = 0; i < used_list.Count; i++)
			{
				Skill skill = BattleSystem.instance.AllyTeam.Skills_UsedDeck.Find((Skill a) => a.CharinfoSkilldata == used_list[i].CharinfoSkilldata);
				if (skill == null)
				{
					skill = BattleSystem.instance.AllyTeam.Skills_Deck.Find((Skill a) => a.CharinfoSkilldata == used_list[i].CharinfoSkilldata);
				}
				if (skill != null)
				{
					BattleSystem.instance.AllyTeam.Skills_UsedDeck.Remove(skill);
				}
			}
			left_times--;
			Effect();
		}
		_ = Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_29_1;
	}
}
