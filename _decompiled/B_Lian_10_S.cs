using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class B_Lian_10_S : Buff, IP_TargetedAlly
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, new GDESkillData(GDEItemKeys.Skill_S_Lian_3_0).Effect_Target.DMG_Per)).ToString());
	}

	public override void Init()
	{
		base.Init();
		PlusStat.Strength = true;
	}

	public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
	{
		foreach (BattleChar SaveTarget in SaveTargets)
		{
			if (SaveTarget.Info.Ally)
			{
				Skill skill2 = Skill.TempSkill(GDEItemKeys.Skill_S_Lian_3_0, base.Usestate_L, base.Usestate_L.MyTeam);
				skill2.PlusHit = true;
				skill2.FreeUse = true;
				BChar.ParticleOut(skill2, Attacker);
				SelfStackDestroy();
				yield return new WaitForSeconds(0.2f);
				break;
			}
		}
	}
}
