using System;
using System.Collections.Generic;
using GameDataEditor;

public class S_Priest_12 : Skill_Extended, IP_Healed
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills_UsedDeck.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills_UsedDeck[i].MySkill.KeyID == GDEItemKeys.Skill_S_Priest_2)
			{
				int index = RandomManager.RandomInt(BChar.GetRandomClass().Main, 0, BattleSystem.instance.AllyTeam.Skills_Deck.Count + 1);
				BattleSystem.instance.AllyTeam.Skills_Deck.Insert(index, BattleSystem.instance.AllyTeam.Skills_UsedDeck[i]);
				BattleSystem.instance.AllyTeam.Skills_UsedDeck.RemoveAt(i);
				i--;
			}
		}
		Predicate<Skill> filter = (Skill s) => s.Master == BChar;
		BattleSystem.DelayInput(P_Priest._Oracle(BChar, isClickDiscard: false, null, filter));
	}

	public void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)
	{
		if (HealedChar == BChar)
		{
			APChange = -1;
		}
	}

	public override void Init()
	{
		APChange = 0;
		base.Init();
	}
}
