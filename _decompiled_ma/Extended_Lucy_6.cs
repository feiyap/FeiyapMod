using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class Extended_Lucy_6 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<Skill> list = new List<Skill>();
		foreach (Skill item2 in BattleSystem.instance.AllyTeam.Skills_Deck)
		{
			if (item2.MySkill.UseAp >= 1 && !item2.MySkill.Rare && !item2.Master.IsLucyNoC)
			{
				list.Add(item2);
			}
		}
		foreach (Skill item3 in BattleSystem.instance.AllyTeam.Skills_UsedDeck)
		{
			if (item3.MySkill.UseAp >= 1 && !item3.MySkill.Rare && !item3.Master.IsLucyNoC)
			{
				list.Add(item3);
			}
		}
		List<Skill> list2 = new List<Skill>();
		for (int i = 0; i < 2; i++)
		{
			if (list.Count != 0)
			{
				Skill item = list.Random(BChar.GetRandomClass().Main);
				Skill skill = list.Random(BChar.GetRandomClass().Main).CloneSkill(Perfect: true);
				list.Remove(item);
				list2.Add(skill);
				skill.Disposable = true;
				skill.NotCount = true;
				skill.AutoDelete = 2;
				skill.isExcept = true;
			}
		}
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list2, Del, ScriptLocalization.System_SkillSelect.CreateSkill));
	}

	public void Del(SkillButton Mybutton)
	{
		for (int i = 0; i < 10 - BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			BattleSystem.instance.AllyTeam.Add(Mybutton.Myskill.CloneSkill(Perfect: true, null, null, NewCharinfo: true), NotDraw: true);
		}
	}
}
