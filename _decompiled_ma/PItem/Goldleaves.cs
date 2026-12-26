namespace PItem;

public class Goldleaves : PassiveItemBase, IP_TurnEnd, IP_BattleEnd
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		base.Stack = 0;
	}

	public void TurnEnd()
	{
		base.Stack++;
		if (base.Stack >= 2)
		{
			ShinyEffect();
			base.Stack = 0;
			Skill lastSkill = BattleSystem.instance.BattleLogs.getLastSkill(isHandLogs: true, OnlyThisTurn: false, (BattleLog log) => log.WhoUse.Info.Ally && log.isUsedinHand && !log.WhoUse.IsLucyNoC, (Skill skill2) => !skill2.FreeUse && !skill2.MySkill.Rare && !skill2.Master.NullCheck());
			if (lastSkill != null)
			{
				Skill skill = lastSkill.CloneSkill();
				BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(lastSkill.Master, skill, Debuff: false, Quick: false, UseButton: false));
			}
		}
	}

	public void BattleEnd()
	{
		base.Stack = 0;
	}
}
