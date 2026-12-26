using System.Collections;
using System.Collections.Generic;
using I2.Loc;

public class S_Ilya_2 : SkillExtedned_IlyaP
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		list.AddRange(MySkill.Master.MyTeam.Skills);
		List<Skill> list2 = new List<Skill>();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] == SkillD)
			{
				list.RemoveAt(i);
				i--;
			}
			else if (list[i].Master == BChar)
			{
				list2.Add(list[i]);
			}
		}
		if (list2.Count == 1)
		{
			list2[0].Delete();
		}
	}

	public override void IlyaWaste()
	{
		base.IlyaWaste();
		BattleSystem.DelayInput(Waste());
	}

	public IEnumerator Waste()
	{
		List<Skill> list = new List<Skill>();
		foreach (Skill item in BChar.MyTeam.Skills_UsedDeck)
		{
			if (!item.Master.IsLucy && !item.MySkill.Rare && item.CharinfoSkilldata != MySkill.CharinfoSkilldata)
			{
				list.Add(item);
			}
		}
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.DrawSkill));
		yield return null;
	}

	public void Del(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.MyTeam.ForceDrawF(Mybutton.Myskill, Drawinput);
	}

	public void Drawinput(Skill skill)
	{
		skill.ExtendedAdd(new Skill_Extended
		{
			APChange = -1
		});
	}
}
