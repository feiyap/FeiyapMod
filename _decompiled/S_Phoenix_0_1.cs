using System.Collections;
using System.Collections.Generic;

public class S_Phoenix_0_1 : Skill_Extended, IP_ParticleOut_After
{
	public IEnumerator ParticleOut_After(Skill SkillD, List<BattleChar> Targets)
	{
		yield return null;
		Targets[0].Damage(BChar, (int)(BChar.GetStat.atk * 0.5f), Cri: false, Pain: true);
		BChar.Heal(BChar, (float)BChar.GetStat.maxhp * 0.33f, BChar.GetCri(BChar), Force: true);
	}
}
