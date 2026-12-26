using System.Collections.Generic;
using GameDataEditor;

public class Extended_PharosHealer_T_2_0 : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		BChar.Heal(BChar, 50, 0, 0);
		if (!hit)
		{
			return;
		}
		List<Skill> list = new List<Skill>();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.Master == hit)
			{
				list.Add(skill);
			}
		}
		if (list.Count != 0)
		{
			list.Random(BChar.GetRandomClass().Main).ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_PharosHealer_Ex_0));
		}
	}
}
