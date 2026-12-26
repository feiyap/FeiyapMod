using System.Collections;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class B_Enemy_Boss_Reaper_P_0 : Buff, IP_Hit, IP_Awake
{
	public void Awake()
	{
		if (base.Usestate_L.BuffFind(GDEItemKeys.Buff_B_Enemy_Boss_Reaper_P) && !(base.Usestate_L.BuffReturn(GDEItemKeys.Buff_B_Enemy_Boss_Reaper_P) as B_Enemy_Boss_Reaper_P).firsthit)
		{
			BattleSystem.DelayInput(BattleText.InstBattleText_Co(base.Usestate_L, ScriptLocalization.CharText_Enemy_Reaper.FirstHit_0, targetlook: true, -1, 0.5f));
			(base.Usestate_L.BuffReturn(GDEItemKeys.Buff_B_Enemy_Boss_Reaper_P) as B_Enemy_Boss_Reaper_P).firsthit = true;
		}
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (base.StackNum >= 1 && SP.SkillKey == GDEItemKeys.Skill_S_Boss_Reaper_0)
		{
			MasterAudio.PlaySound("The Big Clock");
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Boss_Reaper_0_PlusHit, SP.UseStatus, SP.UseStatus.MyTeam);
			skill.PlusHit = true;
			skill.ExtendedAdd(new Extended_Reaper_Plushit());
			SP.UseStatus.ParticleOut(skill, BattleSystem.instance.AllyTeam.AliveChars);
			BattleSystem.DelayInput(Input());
		}
	}

	public IEnumerator Input()
	{
		yield return new WaitForSecondsRealtime(1f);
		if (Misc.RandomPer(100, 50))
		{
			yield return BattleText.InstBattleText_Co(base.Usestate_L, ScriptLocalization.CharText_Enemy_Reaper.HitTwice_0, targetlook: true, -1, 0.5f);
		}
		else
		{
			yield return BattleText.InstBattleText_Co(base.Usestate_L, ScriptLocalization.CharText_Enemy_Reaper.HitTwice_1, targetlook: true, -1, 0.5f);
		}
	}
}
