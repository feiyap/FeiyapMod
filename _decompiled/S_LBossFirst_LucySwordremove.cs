using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_LBossFirst_LucySwordremove : Skill_Extended
{
	public int Num = 3;

	public override bool TargetSelectExcept(BattleChar ExceptTarget)
	{
		if (ExceptTarget.Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_0)
		{
			return false;
		}
		return true;
	}

	public override void Init()
	{
	}

	public override bool Terms()
	{
		return base.Terms();
	}

	public override void FixedUpdate()
	{
		if (BattleSystem.instance.GetBattleValue<BV_LBossFirst_LucySwordremove>() == null)
		{
			BattleSystem.instance.BattleValues.Add(new BV_LBossFirst_LucySwordremove());
		}
		else
		{
			Num = BattleSystem.instance.GetBattleValue<BV_LBossFirst_LucySwordremove>().UseNum;
		}
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", Num.ToString());
	}

	public override void SkillUseHandBefore()
	{
		if (Num <= 1)
		{
			MySkill.Disposable = true;
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		((GameObject)Object.Instantiate(Resources.Load("Particle/LastBoss/Lboss_Lucy_SwordBreakP"), new Vector3(0f, 0f, 15f), Quaternion.identity)).GetComponent<SkillParticle>().init(null, BattleSystem.instance.AllyTeam.LucyAlly, new List<BattleChar>());
		BattleSystem.instance.GetBattleValue<BV_LBossFirst_LucySwordremove>().UseNum--;
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(BattleSystem.instance.EnemyTeam.AliveChars);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_0)
			{
				try
				{
					list[i].Dead();
				}
				catch
				{
				}
			}
		}
	}
}
