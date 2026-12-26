using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Extended_Joey_7_6 : Skill_Extended
{
	public override string ExtendedDes()
	{
		return base.ExtendedDes().Replace("&a", ((int)(BChar.GetStat.atk * 1.25f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInput(Effect());
	}

	public IEnumerator Effect()
	{
		yield return new WaitForSecondsRealtime(0.3f);
		if (BattleSystem.instance.EnemyTeam.AliveChars.Count != 0)
		{
			BattleChar battleChar = BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main);
			battleChar.Damage(BChar, (int)(BChar.GetStat.atk * 1.25f), BChar.GetCri(battleChar));
		}
	}
}
