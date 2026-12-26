using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class S_Trisha_10_LucyDraw : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.Info.KeyData == GDEItemKeys.Character_Trisha)
			{
				P_Trisha.TrishaPassive(aliveChar);
				break;
			}
		}
		BattleSystem.DelayInput(DrawEffect());
	}

	public IEnumerator DrawEffect()
	{
		for (int i = 0; i < 2; i++)
		{
			List<Skill> list = new List<Skill>();
			list.AddRange(BChar.MyTeam.Skills_Deck);
			if (list.Count != 0)
			{
				list.Sort((Skill x1, Skill x2) => x2._AP.CompareTo(x1._AP));
				yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.AllyTeam._ForceDraw(list[0]));
			}
		}
	}
}
