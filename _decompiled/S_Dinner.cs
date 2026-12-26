using System.Collections.Generic;
using DarkTonic.MasterAudio;

public class S_Dinner : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		MasterAudio.PlaySound("Food Eat 02");
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.Heal(BattleSystem.instance.DummyChar, (int)Misc.PerToNum(aliveChar.Info.get_stat.maxhp, 60f), Cri: false, Force: true);
		}
	}
}
