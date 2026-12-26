using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Lucy_CasinoDLC_3 : Skill_Extended
{
	private Skill SaveSkill = new Skill();

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		SaveSkill = null;
		BattleSystem.instance.AllyTeam.Draw(delegate(Skill s)
		{
			SaveSkill = s;
		});
		List<Skill> list = new List<Skill>();
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_CasinoDLC_3_0, MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_CasinoDLC_3_1, MySkill.Master, MySkill.Master.MyTeam));
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	public void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_CasinoDLC_3_0 && SaveSkill != null && !SaveSkill.Master.NullCheck())
		{
			Skill skill = SaveSkill.CloneSkill(Perfect: false, null, null, NewCharinfo: true);
			skill.isExcept = true;
			BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_CasinoDLC_3_1)
		{
			BattleSystem.instance.AllyTeam.Draw();
		}
	}
}
