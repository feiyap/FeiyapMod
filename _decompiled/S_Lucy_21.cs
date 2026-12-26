using System.Collections.Generic;
using I2.Loc;

public class S_Lucy_21 : Skill_Extended
{
	private Skill SkillSave;

	private List<Skill_Extended> EnforceList = new List<Skill_Extended>();

	public override bool SkillTargetSelectExcept(Skill ExceptSkill)
	{
		if (ExceptSkill.Master.IsLucyNoC || ExceptSkill.Enforce)
		{
			return true;
		}
		return false;
	}

	public override void SkillTargetSingle(List<Skill> Targets)
	{
		SkillSave = Targets[0];
		List<Skill_Extended> list = new List<Skill_Extended>();
		list.AddRange(PlayData.GetBattleEnforce(Targets[0]).Random(BChar.GetRandomClass().Main, 2));
		EnforceList.AddRange(list);
		List<Skill> list2 = new List<Skill>();
		for (int i = 0; i < 2; i++)
		{
			Skill skill = Targets[0].CloneSkill(Perfect: true);
			skill.ExtendedAdd(list[i]);
			list2.Add(skill);
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list2, SkillSelect, ScriptLocalization.UI_Enforce.SelectEnforce));
	}

	public void SkillSelect(SkillButton Mybutton)
	{
		Skill_Extended extended = null;
		foreach (Skill_Extended i in Mybutton.Myskill.AllExtendeds)
		{
			if (i.Data != null)
			{
				i.ExtendedName();
				if (EnforceList.Find((Skill_Extended a) => a.ExtendedName() == i.ExtendedName()) != null)
				{
					extended = Skill_Extended.DataToExtended(i.Data.Key);
				}
			}
		}
		SkillSave.ExtendedAdd_Battle(extended);
		SkillSave.MyButton.InputData(SkillSave);
		BattleSystem.instance.AllyTeam.Draw();
	}
}
