using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class S_BombClown_B_1 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInputAfter(Draw());
	}

	public IEnumerator Draw()
	{
		yield return new WaitForSecondsRealtime(0.2f);
		BattleSystem.instance.AllyTeam.Draw();
		P_BombClown_0.BombAdd();
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		if (hit.HP <= 0 && !BattleSystem.instance.GetBattleValue<BV_S2_BombClownBombNum>().CrowdSound)
		{
			MasterAudio.PlaySound("BombClown_1");
			BattleSystem.instance.GetBattleValue<BV_S2_BombClownBombNum>().CrowdSound = true;
		}
	}

	public override void SkillKillDummy(SkillParticle SP)
	{
		if (Misc.RandomPer(100, 50))
		{
			MasterAudio.PlaySound("BombClown_Kill1");
		}
		else
		{
			MasterAudio.PlaySound("BombClown_Kill0");
		}
	}
}
