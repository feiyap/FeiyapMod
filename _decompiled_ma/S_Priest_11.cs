using System.Collections.Generic;

public class S_Priest_11 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (BattleChar Target in Targets)
		{
			List<Buff> buffs = Target.GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, IsDisable: true);
			if (buffs.Count >= 1)
			{
				buffs.Random(BChar.GetRandomClass().Main).SelfDestroy();
			}
		}
	}
}
