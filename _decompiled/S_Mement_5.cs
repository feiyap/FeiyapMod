using System.Collections;
using System.Linq;
using GameDataEditor;
using UnityEngine;

public class S_Mement_5 : Skill_Extended, IP_SkillCastingStart, IP_SkillCastingQuit
{
	public void SkillCasting(CastingSkill ThisSkill)
	{
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.BuffAdd(GDEItemKeys.Buff_B_Mement_5, BChar);
		}
	}

	public void SkillCastingQuit(CastingSkill ThisSkill)
	{
		BattleSystem.DelayInputAfter(Del(ThisSkill));
	}

	private IEnumerator Del(CastingSkill ThisSkill)
	{
		yield return new WaitForFixedUpdate();
		if (BattleSystem.instance.CastSkills.Any((CastingSkill i) => i != ThisSkill && i.skill.MySkill.KeyID == GDEItemKeys.Skill_S_Mement_5) || BattleSystem.instance.SaveSkill.Any((CastingSkill i) => i != ThisSkill && i.skill.MySkill.KeyID == GDEItemKeys.Skill_S_Mement_5))
		{
			yield break;
		}
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.BuffRemove(GDEItemKeys.Buff_B_Mement_5, BChar);
		}
	}

	public override void SkillUseHand(BattleChar Target)
	{
		BattleSystem.instance.AllyTeam.Draw();
		BChar.BuffAdd(GDEItemKeys.Buff_B_Mement_P_S, BChar);
	}
}
