using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_LucyD_13 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<Skill> list = new List<Skill>();
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LucyD_13_0, MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LucyD_13_1, MySkill.Master, MySkill.Master.MyTeam));
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	public void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_LucyD_13_0)
		{
			BattleSystem.instance.AllyTeam.Draw(2);
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_LucyD_13_1)
		{
			BattleSystem.instance.AllyTeam.AP += 3;
		}
	}
}
