using System.Collections.Generic;

public class S_SilverStein_12 : Skill_Extended, IP_LogHandUpdate
{
	private int num;

	public override void Init()
	{
		base.Init();
		BattleExtended = true;
		OnePassive = true;
	}

	public override void HandInit()
	{
		base.HandInit();
		if (BattleSystem.instance != null && BattleSystem.instance.TurnNum >= 1)
		{
			Skill lastSkill = BattleSystem.instance.BattleLogs.getLastSkill(isHandLogs: true, OnlyThisTurn: false, (BattleLog log) => log.WhoUse.Info.Ally && !log.WhoUse.Dummy, (Skill skill) => !skill.FreeUse && skill.UsedApNum >= 0 && skill != MySkill);
			if (lastSkill != null)
			{
				num = lastSkill.UsedApNum;
			}
			if (MySkill.BasicSkill || MySkill.GetIsSkillinHand)
			{
				APChange = -(num * 2);
			}
			else
			{
				APChange = 0;
			}
		}
	}

	public void LogHandUpdate(BattleLog log)
	{
		if (log.WhoUse.Info.Ally && !log.WhoUse.Dummy && !log.UsedSkill.FreeUse && log.UsedSkill.UsedApNum >= 0 && log.UsedSkill != MySkill && !log.isBasicSkill)
		{
			num = log.UsedSkill.UsedApNum;
			if (MySkill.BasicSkill || MySkill.GetIsSkillinHand)
			{
				APChange = -(num * 2);
			}
			else
			{
				APChange = 0;
			}
		}
	}

	public override void SkillUseHand(BattleChar Target)
	{
		base.SkillUseHand(Target);
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		PlusSkillStat.cri = 0f;
		if (MySkill.UsedApNum >= 3)
		{
			PlusSkillStat.cri = 100f;
			foreach (BattleChar i in BattleSystem.instance.EnemyTeam.AliveChars)
			{
				if (!(Targets.Find((BattleChar a) => a == i) == null))
				{
					continue;
				}
				foreach (BuffTag item in MySkill.ReturnTargetBuffs())
				{
					i.BuffAdd(item.BuffData.Key, BChar, hide: false, item.PlusTagPer);
				}
			}
		}
		base.SkillUseSingle(SkillD, Targets);
	}

	public override void DiscardSingle(bool Click)
	{
		base.DiscardSingle(Click);
		APChange = 0;
	}
}
