using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Potion_Healer : Extended_PotionIdentify
{
	public List<Skill> Savesk;

	public override bool TargetSelectExcept(BattleChar ExceptTarget)
	{
		if (ExceptTarget.Info.GetData.Role.Key == GDEItemKeys.CharRole_Role_Support)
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
		list2.AddRange(list.Random(BChar.GetRandomClass().Main, 5));
		Savesk = new List<Skill>();
		Savesk.Clear();
		foreach (GDESkillData item2 in list2)
		{
			Skill skill = Skill.TempSkill(item2.Key, Targets[0], Targets[0].MyTeam);
			skill.APChange = -1;
			skill.isExcept = true;
			skill.AutoDelete = 1;
			Savesk.Add(skill);
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(Savesk, Skillbutton, ScriptLocalization.System_SkillSelect.CreateSkill));
	}

	public void Skillbutton(SkillButton mybutton)
	{
		BattleSystem.instance.AllyTeam.Add(mybutton.Myskill, NotDraw: true);
		Savesk.Remove(mybutton.Myskill);
		BattleSystem.DelayInputAfter(BattleSystem.I_OtherSkillSelect(Savesk, Skillbutton2, ScriptLocalization.System_SkillSelect.CreateSkill));
	}

	public void Skillbutton2(SkillButton mybutton)
	{
		BattleSystem.instance.AllyTeam.Add(mybutton.Myskill, NotDraw: true);
	}
}
