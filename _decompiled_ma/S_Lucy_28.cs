using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class S_Lucy_28 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInput(Del());
	}

	private IEnumerator Del()
	{
		int i;
		for (i = 0; i < BattleSystem.instance.AllyTeam.Skills_UsedDeck.Count; i++)
		{
			BattleSystem.instance.AllyTeam.Skills_UsedDeck[i].ExtendedAdd_Battle(GDEItemKeys.SkillExtended_S_Lucy_28_0);
			yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.AllyTeam._UsedDeckToDeck(BattleSystem.instance.AllyTeam.Skills_UsedDeck[i]));
			i--;
		}
		BattleSystem.instance.AllyTeam.ShuffleDeck();
		BattleSystem.instance.AllyTeam.Draw();
	}
}
