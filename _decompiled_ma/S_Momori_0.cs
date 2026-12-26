using System.Collections.Generic;
using GameDataEditor;

public class S_Momori_0 : Skill_Momori
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)((float)BChar.GetStat.maxhp * 0.333f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		for (int i = 0; i < Targets.Count; i++)
		{
			if (Targets[i] is BattleEnemy && (Targets[i] as BattleEnemy).istaunt)
			{
				Targets[i].BuffAdd(GDEItemKeys.Buff_B_Momori_0, BChar);
				continue;
			}
			List<S_Momori_P> momoriPskill = GetMomoriPskill();
			int num = 0;
			if (num < momoriPskill.Count)
			{
				momoriPskill[num].SaveDMG -= (int)((float)BChar.GetStat.maxhp * 0.333f);
				if (momoriPskill[num].SaveDMG <= 0)
				{
					momoriPskill[num].SaveDMG = 0;
				}
			}
			Targets[i].BuffAdd(GDEItemKeys.Buff_B_EnemyTaunt, BChar);
		}
		base.SkillUseSingle(SkillD, Targets);
	}
}
