using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class Extended_S2_MainBoss_1_Lucy_0 : Skill_Extended
{
	public int Num = 3;

	public override void Init()
	{
	}

	public override void FixedUpdate()
	{
		if (BattleSystem.instance.GetBattleValue<BV_S2_Mainboss_1_Lucy_0>() == null)
		{
			BattleSystem.instance.BattleValues.Add(new BV_S2_Mainboss_1_Lucy_0());
		}
		else
		{
			Num = BattleSystem.instance.GetBattleValue<BV_S2_Mainboss_1_Lucy_0>().UseNum;
		}
	}

	public override void SkillUseHandBefore()
	{
		if (Num <= 1)
		{
			Disposable = true;
			SetNonDisposable = false;
		}
		else
		{
			Disposable = false;
			SetNonDisposable = true;
		}
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", Num.ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (!BattleSystem.instance.GetBattleValue<BV_S2_Mainboss_1_Lucy_0>().Talk)
		{
			BattleSystem.instance.GetBattleValue<BV_S2_Mainboss_1_Lucy_0>().Talk = true;
			for (int num = BattleSystem.instance.EnemyList.Count - 1; num >= 0; num--)
			{
				if (BattleSystem.instance.EnemyList[num].Info.KeyData == GDEItemKeys.Enemy_S2_MainBoss_1_0)
				{
					BattleSystem.DelayInput(BattleText.InstBattleText_Co(BattleSystem.instance.EnemyList[num], ScriptLocalization.CharText_Enemy_LubySp.Lucy2));
				}
				if (BattleSystem.instance.EnemyList[num].Info.KeyData == GDEItemKeys.Enemy_S2_MainBoss_1_1)
				{
					BattleSystem.DelayInput(BattleText.InstBattleText_Co(BattleSystem.instance.EnemyList[num], ScriptLocalization.CharText_Enemy_LubySp.Lucy));
				}
			}
		}
		BattleSystem.instance.GetBattleValue<BV_S2_Mainboss_1_Lucy_0>().UseNum--;
		foreach (BattleChar Target in Targets)
		{
			if (Target.BuffReturn(GDEItemKeys.Buff_B_S2_Mainboss_1_LeftDebuff) != null)
			{
				Target.BuffReturn(GDEItemKeys.Buff_B_S2_Mainboss_1_LeftDebuff).SelfDestroy();
			}
			if (Target.BuffReturn(GDEItemKeys.Buff_B_S2_Mainboss_1_RightDebuf) != null)
			{
				Target.BuffReturn(GDEItemKeys.Buff_B_S2_Mainboss_1_RightDebuf).SelfDestroy();
			}
		}
	}
}
