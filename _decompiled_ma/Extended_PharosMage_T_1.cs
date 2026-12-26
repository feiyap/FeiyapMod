using System.Collections.Generic;

public class Extended_PharosMage_T_1 : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		List<Skill> list = new List<Skill>();
		foreach (Skill skill in hit.MyTeam.Skills)
		{
			if (skill.Master == hit)
			{
				list.Add(skill);
			}
		}
		_ = list.Count;
	}
}
