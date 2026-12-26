using System.Collections.Generic;

public class S_Vaccine : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (Buff buff in Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, IsDisable: true))
		{
			Targets[0].BuffRemove(buff.BuffData.Key);
		}
		Targets[0].Damage(BChar, 5, Cri: false, Pain: true);
	}
}
