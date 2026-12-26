using System.Collections.Generic;
using System.Linq;

public class Extended_Prime_S_3 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (BattleChar Target in Targets)
		{
			foreach (Buff buff in Target.Buffs)
			{
				if (buff.BuffData.Hide)
				{
					continue;
				}
				if (buff.BuffData.Debuff)
				{
					buff.TurnUpdate();
				}
				else
				{
					if (buff.BuffData.LifeTime == 0f || buff.BuffExtended.Any((Buff_Ex p) => p is BuffEx_Prime_S_3))
					{
						continue;
					}
					foreach (StackBuff item in buff.StackInfo)
					{
						item.RemainTime++;
					}
					buff.AddBuffEx(new BuffEx_Prime_S_3());
				}
			}
		}
	}
}
