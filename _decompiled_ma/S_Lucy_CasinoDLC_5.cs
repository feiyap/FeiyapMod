using System.Collections;
using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

public class S_Lucy_CasinoDLC_5 : Skill_Extended
{
	private List<Skill> SavedSkills = new List<Skill>();

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		PassiveBase passiveBase = BattleSystem.instance.BattleExtended.Find((PassiveBase i) => i is BE_Lucy_CasinoDLC_5);
		if (passiveBase == null)
		{
			return;
		}
		List<Skill> savedSkills = (passiveBase as BE_Lucy_CasinoDLC_5).SavedSkills;
		SavedSkills.Clear();
		foreach (Skill item in savedSkills)
		{
			if (item != null && !item.Master.NullCheck() && !item.MySkill.Rare && item.MySkill.User != "Lucy")
			{
				SavedSkills.Add(item);
			}
		}
		BattleSystem.DelayInputAfter(Del("2"));
		BattleSystem.DelayInputAfter(Del("1"));
	}

	private IEnumerator Del(string num)
	{
		yield return new WaitForFixedUpdate();
		if (SavedSkills.Count > 0)
		{
			yield return BattleSystem.I_OtherSkillSelect(SavedSkills, SkillButton, ScriptLocalization.System_SkillSelect.UseSkillSelect + " (" + string.Format(ScriptLocalization.System_SkillSelect.RemainCount, num) + ")");
		}
	}

	public void SkillButton(SkillButton Mybutton)
	{
		SavedSkills.Remove(Mybutton.Myskill);
		Skill skill = Mybutton.Myskill.CloneSkill(Perfect: true, null, null, NewCharinfo: true);
		BattleTeam.SkillRandomUse(skill.Master, skill, Debuff: false, Quick: false, UseButton: false);
	}
}
