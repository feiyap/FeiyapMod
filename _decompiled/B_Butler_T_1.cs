using System.Collections.Generic;
using GameDataEditor;

public class B_Butler_T_1 : Buff, IP_PlayerTurn_1, IP_SkillUse_User
{
	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		foreach (BattleChar Target in Targets)
		{
			if (Target == base.Usestate_L)
			{
				SelfDestroy();
				break;
			}
		}
	}

	public void Turn1()
	{
		if (base.Usestate_F.IsDead)
		{
			SelfDestroy();
			return;
		}
		List<Skill> list = new List<Skill>();
		AI aI = new AI();
		aI.Set(BattleSystem.instance.EnemyTeam.DummyCharEnemy);
		foreach (Skill skill2 in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill2.Master == BChar)
			{
				List<BattleChar> list2 = aI.TargetSelect(skill2);
				if (list2.Count != 0 && list2[0].Info.Ally)
				{
					list.Add(skill2);
				}
			}
		}
		if (list.Count != 0)
		{
			Skill skill = list.Random(BChar.GetRandomClass().Main);
			skill.NotCount = true;
			BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.instance.ForceAction(skill, base.Usestate_F, UseButton: true, Debuff: true, Quick: false));
		}
	}
}
