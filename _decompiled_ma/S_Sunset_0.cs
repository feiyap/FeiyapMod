using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DarkTonic.MasterAudio;
using UnityEngine;

public class S_Sunset_0 : Skill_Extended
{
	private int plus_count;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		plus_count = BattleSystem.instance.AllyTeam.Skills.Count();
		BattleSystem.DelayInput(Whisles());
		if (plus_count != 0)
		{
			for (int i = 1; i <= plus_count; i++)
			{
				BattleSystem.DelayInput(PlusAttack(i));
			}
		}
		else
		{
			BattleSystem.DelayInput(EndWhisles());
		}
	}

	public IEnumerator Whisles()
	{
		MasterAudio.PlaySound("DualWhisles");
		MasterAudio.PlaySound("WesternWind");
		MasterAudio.FadeBusToVolume("BGM", 0.2f, 0.5f);
		BattleSystem.instance.BlackBackground.SetBackgroundDirect(0.5f, 1.5f);
		yield return new WaitForSecondsRealtime(1f);
		yield return new WaitForSecondsRealtime(2f);
	}

	public IEnumerator EndWhisles()
	{
		yield return new WaitForSecondsRealtime(1f);
		MasterAudio.FadeBusToVolume("BGM", 1f, 1f);
		yield return BackgroundOff();
	}

	public IEnumerator BackgroundOff()
	{
		BattleSystem.instance.BlackBackground.SetBackgroundDirectOff();
		yield return null;
	}

	public IEnumerator PlusAttack(int now_hit)
	{
		yield return new WaitForFixedUpdate();
		Skill skill = Skill.TempSkill("S_Sunset_1", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
		skill.FreeUse = true;
		Skill_Extended skill_Extended = new Skill_Extended();
		skill_Extended.PlusSkillStat.Penetration = 100f;
		skill.ExtendedAdd(skill_Extended);
		if (now_hit != plus_count)
		{
			skill.NoAttackTimeWait = true;
		}
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(BattleSystem.instance.EnemyTeam.AliveChars);
		BattleSystem.instance.AllyTeam.LucyChar.ParticleOut(skill, list.Random(skill.Master.GetRandomClass().Main));
		if (now_hit == plus_count)
		{
			yield return EndWhisles();
		}
	}
}
