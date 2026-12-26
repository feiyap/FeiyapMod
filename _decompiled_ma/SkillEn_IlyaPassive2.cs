using System.Collections;
using System.Collections.Generic;

public class SkillEn_IlyaPassive2 : Skill_Extended
{
	public override void SkillUseHand(BattleChar Target)
	{
		base.SkillUseHand(Target);
		List<Skill> list = new List<Skill>();
		list.AddRange(MySkill.Master.MyTeam.Skills);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] == MySkill)
			{
				list.RemoveAt(i);
				break;
			}
		}
		if (list.Count >= 1)
		{
			BattleSystem.DelayInput(Waste(list[list.Count - 1]));
		}
		BattleSystem.instance.AllyTeam.Draw();
	}

	public IEnumerator Waste(Skill SelectSkill)
	{
		SelectSkill.Delete();
		yield return null;
	}
}
