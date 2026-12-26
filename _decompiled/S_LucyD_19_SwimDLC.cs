using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using I2.Loc;

public class S_LucyD_19_SwimDLC : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LucyD_19_0_SwimDLC, MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LucyD_19_1_SwimDLC, MySkill.Master, MySkill.Master.MyTeam));
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	public void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_LucyD_19_0_SwimDLC)
		{
			BattleSystem.instance.AllyTeam.Draw(2);
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_LucyD_19_1_SwimDLC && BattleSystem.instance.AllyTeam.Skills_UsedDeck.Count > 0)
		{
			Skill skill = BattleSystem.instance.AllyTeam.Skills_UsedDeck.FirstOrDefault((Skill s) => s.CharinfoSkilldata != MySkill.CharinfoSkilldata);
			if (skill != null)
			{
				BattleSystem.instance.AllyTeam.ForceDrawF(skill);
			}
		}
	}
}
