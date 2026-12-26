using System.Collections;
using UnityEngine;

namespace EItem;

public class WhiteMoonSword : EquipBase, IP_SkillUse_Target, IP_PlayerTurn
{
	private int num;

	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		if (DMG >= 1 && Cri && num > 0 && SP.LastHit && !SP.SkillData.PlusHit && SP.SkillData.IsDamage)
		{
			BattleSystem.DelayInput(Delay(hit, SP.UseStatus));
			num--;
		}
	}

	public IEnumerator Delay(BattleChar Target, BattleChar user)
	{
		yield return new WaitForSecondsRealtime(0.1f);
		Skill skill = Skill.TempSkill("S_WhiteMoonSword", user, BChar.MyTeam);
		skill.PlusHit = true;
		skill.FreeUse = true;
		user.ParticleOut(skill, Target);
		BChar.Heal(BChar, 0, 5, 0);
	}

	public void Turn()
	{
		num = 1;
	}

	public override void Init()
	{
		base.Init();
		PlusStat.PlusCriDmg = 40f;
		PlusStat.atk = 1f;
	}
}
