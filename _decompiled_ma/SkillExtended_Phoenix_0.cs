using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class SkillExtended_Phoenix_0 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&b", "33%").Replace("&a", ((int)(BChar.GetStat.atk * 0.5f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (BChar.HP <= 0 && RandomManager.RandomPer(BChar.GetRandomClass().Main, 100, 50))
		{
			BattleSystem.DelayInput(PlusHit());
		}
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		BChar.Heal(BChar, (float)BChar.GetStat.maxhp * 0.33f, BChar.GetCri(BChar), Force: true);
	}

	public IEnumerator PlusHit()
	{
		BattleChar Temp = null;
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			if (aliveChar != BChar)
			{
				if (Temp == null)
				{
					Temp = aliveChar;
				}
				if (Temp.HP >= aliveChar.HP)
				{
					Temp = aliveChar;
				}
			}
		}
		yield return new WaitForSecondsRealtime(0.5f);
		BChar.ParticleOut(MySkill, Skill.TempSkill(GDEItemKeys.Skill_S_Phoenix_0_1, BChar, BChar.MyTeam), Temp);
	}
}
