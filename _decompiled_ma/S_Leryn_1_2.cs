using System.Collections.Generic;

public class S_Leryn_1_2 : SkillExtended_SkillUnder5
{
	public override void Under5EffectUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.Under5EffectUseSingle(SkillD, Targets);
		List<Buff> buffs = Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, IsDisable: true);
		if (buffs.Count != 0)
		{
			Targets[0].BuffRemove(buffs.Random(BChar.GetRandomClass().Main).BuffData.Key);
		}
	}
}
