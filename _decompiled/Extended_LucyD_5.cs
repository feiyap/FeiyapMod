using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class Extended_LucyD_5 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<Skill> list = new List<Skill>();
		List<Skill> list2 = new List<Skill>();
		list2.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
		for (int i = 0; i < 3; i++)
		{
			if (list2.Count != 0)
			{
				Skill item = list2.Random(BChar.GetRandomClass().Main);
				list2.Remove(item);
				list.Add(item);
			}
		}
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.DrawSkill));
	}

	public void Del(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.MyTeam.Draw(Mybutton.Myskill);
		BattleSystem.DelayInput(Delay());
	}

	public IEnumerator Delay()
	{
		List<Skill> list = new List<Skill>();
		List<Skill> list2 = new List<Skill>();
		list2.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
		for (int i = 0; i < 3; i++)
		{
			if (list2.Count != 0)
			{
				Skill item = list2.Random(BChar.GetRandomClass().Main);
				list2.Remove(item);
				list.Add(item);
			}
		}
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del2, ScriptLocalization.System_SkillSelect.DrawSkill));
		yield return null;
	}

	public void Del2(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.MyTeam.Draw(Mybutton.Myskill);
	}
}
