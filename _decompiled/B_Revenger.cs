using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_Revenger : Buff, IP_Hit, IP_Dodge
{
	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (SP.UseStatus.Info.Ally != BChar.Info.Ally && !SP.SkillData.PlusHit)
		{
			SelfDestroy();
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Revenge, BChar, BChar.MyTeam);
			skill.FreeUse = true;
			skill.PlusHit = true;
			BattleSystem.DelayInput(Wait());
			BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, SP.UseStatus, UseButton: false, Debuff: false, Quick: true));
		}
	}

	public void Dodge(BattleChar Char, SkillParticle SP)
	{
		if (Char == BChar && SP.UseStatus.Info.Ally != BChar.Info.Ally && !SP.SkillData.PlusHit)
		{
			SelfDestroy();
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Revenge, BChar, BChar.MyTeam);
			skill.FreeUse = true;
			skill.PlusHit = true;
			BattleSystem.DelayInput(Wait());
			BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, SP.UseStatus, UseButton: false, Debuff: false, Quick: true));
		}
	}

	public IEnumerator Wait()
	{
		yield return new WaitForSeconds(0.5f);
	}
}
