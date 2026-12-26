using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Lucy_24 : Skill_Extended
{
	private int mana;

	public override void SkillTargetSingle(List<Skill> Targets)
	{
		mana = Targets[0].AP;
		if (mana >= 4)
		{
			mana = 4;
		}
		Targets[0].Delete();
		List<Skill> list = new List<Skill>();
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_24_0, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
		Skill skill2 = Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_24_1, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
		list.Add(skill);
		list.Add(skill2);
		S_Lucy_24_0 s_Lucy_24_ = new S_Lucy_24_0();
		s_Lucy_24_.Mana = mana;
		S_Lucy_24_0 s_Lucy_24_2 = new S_Lucy_24_0();
		s_Lucy_24_2.Mana = mana;
		skill.ExtendedAdd(s_Lucy_24_);
		skill2.ExtendedAdd(s_Lucy_24_2);
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del2, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	public void Del2(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_24_0)
		{
			BattleSystem.instance.AllyTeam.Draw(mana);
		}
		else
		{
			BattleSystem.instance.AllyTeam.AP += mana;
		}
	}
}
