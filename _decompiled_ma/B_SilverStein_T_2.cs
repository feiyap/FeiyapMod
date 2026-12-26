using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class B_SilverStein_T_2 : Buff, IP_TargetedAlly
{
	public override void Init()
	{
		base.Init();
		PlusStat.AggroPer = 80;
		PlusStat.dod = 15f;
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("a&", ((int)Misc.PerToNum(base.Usestate_L.GetStat.atk, 100f)).ToString()).Replace("b&", (base.Usestate_L.GetStat.HIT_DEBUFF + 110f).ToString());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public IEnumerator Targeted(BattleChar Attacker, List<BattleChar> SaveTargets, Skill skill)
	{
		foreach (BattleChar SaveTarget in SaveTargets)
		{
			if (SaveTarget == BChar)
			{
				Skill skill2 = Skill.TempSkill(GDEItemKeys.Skill_S_SilverStein_2_0, base.Usestate_L, base.Usestate_L.MyTeam);
				skill2.PlusHit = true;
				skill2.FreeUse = true;
				BChar.ParticleOut(skill2, Attacker);
				SelfDestroy();
				yield return new WaitForSeconds(0.2f);
				Skill skill3 = Skill.TempSkill(GDEItemKeys.Skill_S_SilverStein_2, base.Usestate_L, base.Usestate_L.MyTeam);
				BattleSystem.instance.AllyTeam.Add(skill3, NotDraw: true);
			}
		}
	}
}
