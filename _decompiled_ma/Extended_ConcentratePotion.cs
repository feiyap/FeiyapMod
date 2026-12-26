using System.Collections.Generic;

public class Extended_ConcentratePotion : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		List<Skill> list = new List<Skill>();
		foreach (Skill item in hit.MyTeam.Skills_Deck)
		{
			if (item.Master == hit)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			foreach (Skill item2 in hit.MyTeam.Skills_UsedDeck)
			{
				if (item2.Master == hit)
				{
					list.Add(item2);
				}
			}
		}
		if (list.Count != 0)
		{
			Skill skill = list.Random(BChar.GetRandomClass().Main);
			hit.MyTeam.ForceDraw(skill);
		}
	}
}
