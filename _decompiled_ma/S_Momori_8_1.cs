using System.Collections;
using System.Linq;
using GameDataEditor;
using UnityEngine;

public class S_Momori_8_1 : Skill_Extended, IP_DamageTake, IP_SkillCastingStart, IP_SkillCastingQuit
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&c", ((int)(BChar.GetStat.atk * 0.4f)).ToString());
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (Target.Info.Ally && Dmg >= 1)
		{
			SkillBasePlus.Target_BaseDMG = (int)(BChar.GetStat.atk * 0.4f);
		}
	}

	public override void Init()
	{
		base.Init();
		CountingExtedned = true;
	}

	public void SkillCasting(CastingSkill ThisSkill)
	{
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.BuffAdd(GDEItemKeys.Buff_B_Momori_8, BChar);
		}
	}

	public void SkillCastingQuit(CastingSkill ThisSkill)
	{
		BattleSystem.DelayInputAfter(Del(ThisSkill));
	}

	private IEnumerator Del(CastingSkill ThisSkill)
	{
		yield return new WaitForFixedUpdate();
		if (BattleSystem.instance.CastSkills.Any((CastingSkill i) => i != ThisSkill && (i.skill.MySkill.KeyID == GDEItemKeys.Skill_S_Momori_8_0 || i.skill.MySkill.KeyID == GDEItemKeys.Skill_S_Momori_8_1)) || BattleSystem.instance.SaveSkill.Any((CastingSkill i) => i != ThisSkill && (i.skill.MySkill.KeyID == GDEItemKeys.Skill_S_Momori_8_0 || i.skill.MySkill.KeyID == GDEItemKeys.Skill_S_Momori_8_1)))
		{
			yield break;
		}
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.BuffRemove(GDEItemKeys.Buff_B_Momori_8, BChar);
		}
	}
}
