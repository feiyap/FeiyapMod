using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class Extended_MissChain_T_6 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.maxhp, 25f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Targets[0].Damage(Targets[0], (int)Misc.PerToNum(Targets[0].GetStat.maxhp, 25f), Cri: false, Pain: true);
		List<Skill> list = new List<Skill>();
		foreach (Skill item2 in BChar.MyTeam.Skills_Deck)
		{
			if (item2.Master == Targets[0] && !item2.MySkill.Rare)
			{
				list.Add(item2);
			}
		}
		foreach (Skill item3 in BChar.MyTeam.Skills_UsedDeck)
		{
			if (item3.Master == Targets[0] && !item3.MySkill.Rare)
			{
				list.Add(item3);
			}
		}
		List<Skill> list2 = new List<Skill>();
		for (int i = 0; i < 3; i++)
		{
			if (list.Count != 0)
			{
				Skill item = list.Random(BChar.GetRandomClass().Main);
				list.Remove(item);
				list2.Add(item);
			}
		}
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list2, Del, ScriptLocalization.System_SkillSelect.DrawSkill));
	}

	public void Del(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.MyTeam.ForceDrawF(Mybutton.Myskill);
		Skill_Extended skill_Extended = new Skill_Extended();
		skill_Extended.APChange = -2;
		Mybutton.Myskill.ExtendedAdd(skill_Extended);
	}
}
