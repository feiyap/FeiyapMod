using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_S4_King_P1_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		List<BattleAlly> list2 = new List<BattleAlly>();
		list2.AddRange(BattleSystem.instance.AllyList.Random(BChar.GetRandomClass().Main, 2));
		foreach (BattleAlly item in list2)
		{
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_S4_King_P1_0_0, item, item.MyTeam));
		}
		if (list.Count != 0)
		{
			BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.King_0, back: false, ManaView: false));
		}
	}

	public void Del(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.BuffAdd(GDEItemKeys.Buff_B_S4_King_minion_0_0_T, BChar);
	}
}
