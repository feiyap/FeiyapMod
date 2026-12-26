using System.Collections.Generic;
using GameDataEditor;

public class S_Prime_13 : Skill_Extended
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance != null)
		{
			if (BattleSystem.instance.BattleLogs.getLastSkill(isHandLogs: true, OnlyThisTurn: true, (BattleLog log) => log.isUsedinHand, (Skill skill) => !skill.FreeUse && !skill.PlusHit) == null)
			{
				APChange = -1;
			}
			else
			{
				APChange = 0;
			}
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.BuffAdd(GDEItemKeys.Buff_B_Prime_13_T, BChar);
		}
	}

	public override void Init()
	{
		base.Init();
		APChange = 0;
	}
}
