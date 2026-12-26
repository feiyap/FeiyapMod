using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class Extended_Azar_7 : Skill_Extended
{
	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingleAfter(SkillD, Targets);
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.DelayInputAfter(Effect());
	}

	public IEnumerator Effect()
	{
		int Temp = 1;
		List<Skill> list = new List<Skill>();
		list.AddRange(BattleSystem.instance.AllyTeam.Skills);
		foreach (Skill item in list)
		{
			if (item.AP == 0 && item != MySkill)
			{
				Temp++;
				item.Delete();
			}
		}
		for (int i = 0; i < Temp; i++)
		{
			yield return BattleSystem.instance.StartCoroutine(BChar.MyTeam._Draw(1, Drawinput));
		}
	}

	public void Drawinput(Skill skill)
	{
		if (skill.MySkill.KeyID != GDEItemKeys.Skill_S_Azar_7)
		{
			skill.ExtendedAdd(new Extended_Azar_7_0());
		}
	}
}
