using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class SkillExtended_Phoenix_1 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInput(drawco());
	}

	public void DrawInput(Skill skill)
	{
		BattleSystem.DelayInput(Damage(skill));
	}

	public IEnumerator drawco()
	{
		yield return BattleSystem.instance.AllyTeam._Draw(1, DrawInput);
		BattleSystem.DelayInput(Heal());
	}

	public IEnumerator Damage(Skill skill)
	{
		yield return new WaitForSecondsRealtime(0.5f);
		if (skill.MySkill.Category.Key != GDEItemKeys.SkillCategory_LucySkill)
		{
			skill.Master.Damage(BChar, 5, BChar.GetCri(skill.Master), Pain: false, NOEFFECT: false, 0, IgnoreHealingPro: true);
		}
	}

	public IEnumerator Heal()
	{
		yield return new WaitForSecondsRealtime(1f);
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally.HP < ally.Recovery)
			{
				int num = ally.Recovery - ally.HP;
				ally.Heal(BChar, num, Cri: false);
			}
		}
	}
}
