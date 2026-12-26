using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class S_Lucy_25 : Skill_Extended, IP_DamageChange
{
	public int Num;

	public override void HandInit()
	{
		base.HandInit();
		Num = 0;
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		PlusSkillStat.Penetration = 100f;
		APChange = PlayData.TSavedata.StageNum - 1;
		Num = 0;
	}

	public override void Special_PointerEnter(BattleChar Char)
	{
		if (!(Char is BattleEnemy) || !(Char.Info.EnemyCate != GDEItemKeys.EnemyCategory_ECategory_TrialEnemy))
		{
			return;
		}
		if ((Char as BattleEnemy).Boss)
		{
			if (70f >= Misc.NumToPer(Char.GetStat.maxhp, Char.HP))
			{
				EffectView.TextOutSimple(Char, ScriptLocalization.CharText_Ilya.Kill);
			}
		}
		else
		{
			EffectView.TextOutSimple(Char, ScriptLocalization.CharText_Ilya.Kill);
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
	}

	public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
	{
		if (Target is BattleEnemy && Target.Info.EnemyCate != GDEItemKeys.EnemyCategory_ECategory_TrialEnemy)
		{
			if (!(Target as BattleEnemy).Boss)
			{
				if (!View)
				{
					BattleSystem.DelayInput(Dead(Target));
				}
				return 0;
			}
			if (70f >= Misc.NumToPer(Target.GetStat.maxhp, Target.HP))
			{
				if (!View)
				{
					BattleSystem.DelayInput(Dead(Target));
				}
				return 0;
			}
		}
		return Damage;
	}

	public IEnumerator Dead(BattleChar Temp)
	{
		yield return new WaitForFixedUpdate();
		for (int i = 0; i < PlayData.TSavedata.LucySkills.Count; i++)
		{
			if (PlayData.TSavedata.LucySkills[i] == GDEItemKeys.Skill_S_Lucy_25)
			{
				PlayData.TSavedata.LucySkills.RemoveAt(i);
				break;
			}
		}
		Temp.HPToZero();
	}
}
