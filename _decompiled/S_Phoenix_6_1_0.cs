using System.Collections;
using System.Collections.Generic;

public class S_Phoenix_6_1_0 : Skill_Extended, IP_ParticleOut_After
{
	public bool Stop;

	public IEnumerator ParticleOut_After(Skill SkillD, List<BattleChar> Targets)
	{
		if (!Stop && PlayData.TSavedata.Phoenix6_Count < 400)
		{
			PlayData.TSavedata.Phoenix6_Count++;
			if (Targets[0].Info.Ally)
			{
				BattleSystem.DelayInputAfter(S_Phoenix_6_1.EnemyAttack(BChar, Targets[0]));
			}
			else
			{
				BattleSystem.DelayInputAfter(S_Phoenix_6_1.AllyAttack(BChar, Targets[0]));
			}
		}
		yield return null;
	}
}
