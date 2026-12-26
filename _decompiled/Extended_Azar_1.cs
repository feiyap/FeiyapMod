using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class Extended_Azar_1 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.DelayInputAfter(CloneSword());
	}

	public IEnumerator CloneSword()
	{
		int num = 0;
		foreach (Skill skill in BChar.MyTeam.Skills)
		{
			if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_Azar_P_0)
			{
				num++;
			}
		}
		int num2 = 10 - BattleSystem.instance.AllyTeam.Skills.Count;
		if (num >= num2)
		{
			num = num2;
		}
		Azar_Ex_0.SwordAdd(BChar, num);
		yield return null;
	}
}
