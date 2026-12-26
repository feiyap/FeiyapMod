using System.Collections.Generic;

public class S_DivineSword : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		int num = 0;
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			num += aliveChar.GetBuffs(BattleChar.GETBUFFTYPE.BUFF, IsDisable: false).Count;
		}
		Targets[0].Damage(BChar, num * 5, Cri: false);
	}
}
