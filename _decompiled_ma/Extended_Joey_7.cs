using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class Extended_Joey_7 : Skill_Extended
{
	private Skill OutPutSkill;

	private int Num;

	public override void Init()
	{
		base.Init();
		Num = 0;
	}

	public override void HandInit()
	{
		base.HandInit();
		Num = 0;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<Skill> list = new List<Skill>();
		OutPutSkill = Skill.TempSkill(GDEItemKeys.Skill_S_Joey_7_Final, BChar, BChar.MyTeam);
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Joey_7_0, BChar, BChar.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Joey_7_1, BChar, BChar.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Joey_7_2, BChar, BChar.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Joey_7_3, BChar, BChar.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Joey_7_4, BChar, BChar.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Joey_7_5, BChar, BChar.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Joey_7_6, BChar, BChar.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Joey_7_7, BChar, BChar.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Joey_7_8, BChar, BChar.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Joey_7_9, BChar, BChar.MyTeam));
		for (int i = 0; i < 2; i++)
		{
			BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list.Random(BChar.GetRandomClass().Main, 3), Del, ScriptLocalization.System_SkillSelect.Joey_7, back: false, ManaView: false));
		}
	}

	public void Del(SkillButton skillButton)
	{
		Num++;
		if (skillButton.Myskill.MySkill.Target.Key == GDEItemKeys.s_targettype_ally)
		{
			OutPutSkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_ally);
		}
		OutPutSkill.MySkill.Effect_Target.HEAL_Per += skillButton.Myskill.MySkill.Effect_Target.HEAL_Per;
		if (skillButton.Myskill.AllExtendeds.Count != 0)
		{
			OutPutSkill.ExtendedAdd(skillButton.Myskill.AllExtendeds[0]);
		}
		if (skillButton.Myskill.MySkill.Effect_Target.Buffs != null)
		{
			OutPutSkill.MySkill.Effect_Target.Buffs.AddRange(skillButton.Myskill.MySkill.Effect_Target.Buffs);
		}
		if (Num >= 2)
		{
			BattleSystem.instance.AllyTeam.Add(OutPutSkill, NotDraw: true);
			Num = 0;
		}
	}
}
