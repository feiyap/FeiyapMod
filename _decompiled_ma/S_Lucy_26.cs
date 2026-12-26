using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Lucy_26 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		list.AddRange(BChar.MyTeam.Skills_UsedDeck);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_26)
			{
				list.RemoveAt(i);
				i--;
			}
		}
		if (list.Count != 0)
		{
			BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.DrawSkill));
		}
	}

	public void Del(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.MyTeam.ForceDrawF(Mybutton.Myskill);
		Skill_Extended skill_Extended = new Skill_Extended();
		skill_Extended.APChange = -3;
		Mybutton.Myskill.ExtendedAdd(skill_Extended);
	}
}
