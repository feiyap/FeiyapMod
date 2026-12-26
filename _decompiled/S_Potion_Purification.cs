using System.Collections.Generic;

public class S_Potion_Purification : Extended_PotionIdentify
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		for (int i = 0; i < Targets[0].Buffs.Count; i++)
		{
			if (Targets[0].Buffs[i].BuffData.Debuff && !Targets[0].Buffs[i].CantDisable)
			{
				Targets[0].Buffs[i].SelfDestroy();
			}
		}
	}
}
