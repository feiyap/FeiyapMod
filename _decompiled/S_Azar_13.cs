using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Azar_13 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		list.Add(Skill.TempSkill("S_Azar_13_0", MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill("S_Azar_13_1", MySkill.Master, MySkill.Master.MyTeam));
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	public void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == "S_Azar_13_0")
		{
			Azar_Ex_0.SwordAdd(BChar, 2);
		}
		if (Mybutton.Myskill.MySkill.KeyID == "S_Azar_13_1")
		{
			Extended_Azar_0.AzarSwordAdd_InOder(BChar, MySkill);
		}
	}
}
