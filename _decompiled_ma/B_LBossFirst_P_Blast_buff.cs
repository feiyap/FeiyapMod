using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class B_LBossFirst_P_Blast_buff : Buff, IP_SkillUseHand_Team
{
	public void SKillUseHand_Team(Skill skill)
	{
		if (!skill.Master.IsLucy && !skill.IsCreatedInBattle)
		{
			if (base.StackNum == 1)
			{
				BattleSystem.DelayInputAfter(Del());
			}
			SelfStackDestroy();
		}
	}

	private IEnumerator Del()
	{
		List<BattleChar> list = new List<BattleChar>();
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_Blast, BChar, BChar.MyTeam);
		list.AddRange((BChar as BattleEnemy).Ai.TargetSelect(skill));
		BattleSystem.instance.EnemyCastEnqueue(BChar as BattleEnemy, skill, list, BattleSystem.instance.AllyTeam.TurnActionNum + 1);
		yield break;
	}
}
