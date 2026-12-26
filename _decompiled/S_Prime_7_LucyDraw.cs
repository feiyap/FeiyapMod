using System.Collections;
using System.Collections.Generic;

public class S_Prime_7_LucyDraw : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		for (int i = 0; i < 2; i++)
		{
			BattleSystem.DelayInputAfter(Draw());
		}
	}

	public IEnumerator Draw()
	{
		Skill skill = BattleSystem.instance.AllyTeam.Skills_Deck.Find((Skill skill2) => skill2.IsHeal);
		if (skill == null)
		{
			BattleSystem.instance.AllyTeam.Draw();
		}
		else
		{
			Skill_Extended skill_Extended = new Skill_Extended();
			skill_Extended.APChange = -1;
			skill.ExtendedAdd(skill_Extended);
			yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.AllyTeam._ForceDraw(skill));
		}
		yield return null;
	}
}
