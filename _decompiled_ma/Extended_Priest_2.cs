using System.Collections.Generic;
using I2.Loc;

public class Extended_Priest_2 : PriestPBase
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", BattleChar.CalculationResult(BChar.GetStat.reg, 15, 0).ToString()).Replace("&b", ((int)(BChar.GetStat.atk * 1.2f)).ToString());
	}

	public override void FixedUpdate()
	{
		if (PassiveDraw)
		{
			SkillBasePlus.Target_BaseDMG = (int)(BChar.GetStat.atk * 1.2f);
		}
		base.FixedUpdate();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (PassiveDraw)
		{
			SkillBasePlus.Target_BaseDMG = (int)(BChar.GetStat.atk * 1.2f);
		}
	}

	public override void SkillKill(SkillParticle SP)
	{
		foreach (BattleAlly ally in BChar.BattleInfo.AllyList)
		{
			ally.Heal(BChar, BattleChar.CalculationResult(BChar.GetStat.reg, 15, 0), BChar.GetCri(), true);
		}
		if (RandomManager.RandomPer(BChar.GetRandomClass().Main, 100, 50))
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar.GetTopPos(), ScriptLocalization.CharText_Pressel.Skill_2_0, Event: true));
		}
		else
		{
			BattleSystem.instance.StartCoroutine(BattleText.InstBattleTextAlly_Co(BChar.GetTopPos(), ScriptLocalization.CharText_Pressel.Skill_2_1, Event: true));
		}
	}
}
