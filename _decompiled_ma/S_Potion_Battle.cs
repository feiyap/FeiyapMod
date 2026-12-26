using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Potion_Battle : Extended_PotionIdentify
{
	public override bool TargetSelectExcept(BattleChar ExceptTarget)
	{
		if (ExceptTarget.Info.GetData.Role.Key == GDEItemKeys.CharRole_Role_DPS)
		{
			return false;
		}
		return true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<GDESkillData> list = new List<GDESkillData>();
		foreach (GDESkillData item in PlayData.ALLSKILLLIST)
		{
			if (item.User == Targets[0].Info.KeyData)
			{
				list.Add(item);
			}
		}
		List<GDESkillData> list2 = new List<GDESkillData>();
		list2.AddRange(list.Random(BChar.GetRandomClass().Main, 3));
		List<Skill> list3 = new List<Skill>();
		foreach (GDESkillData item2 in list2)
		{
			Skill skill = Skill.TempSkill(item2.Key, Targets[0], Targets[0].MyTeam);
			Skill_Extended skill_Extended = new Skill_Extended();
			skill_Extended.APChange = -1;
			skill.ExtendedAdd_Battle(skill_Extended);
			list3.Add(skill);
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list3, Skillbutton, ScriptLocalization.System_SkillSelect.CreateSkill));
	}

	public void Skillbutton(SkillButton mybutton)
	{
		BattleSystem.instance.AllyTeam.Add(mybutton.Myskill, NotDraw: true);
	}
}
