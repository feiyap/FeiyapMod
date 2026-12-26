using System.Collections.Generic;

public class S_MissChain_11 : MissChainPBase
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (!Fire)
		{
			return;
		}
		foreach (BattleChar Target in Targets)
		{
			List<Buff> list = new List<Buff>();
			list.AddRange(Target.GetBuffs(BattleChar.GETBUFFTYPE.DEBUFF, IsDisable: false));
			list.AddRange(Target.GetBuffs(BattleChar.GETBUFFTYPE.DOT, IsDisable: false));
			foreach (Buff item in list)
			{
				Target.BuffAdd(item.BuffData.Key, item.Usestate_L, hide: false, 300, debuffnonuser: false, item.StackInfo[item.StackInfo.Count - 1].RemainTime);
			}
		}
	}
}
