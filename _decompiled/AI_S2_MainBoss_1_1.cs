using System.Collections.Generic;
using GameDataEditor;

public class AI_S2_MainBoss_1_1 : AI
{
	public AI_S2_MainBoss_1_0 LeftAI
	{
		get
		{
			foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
			{
				if (enemy.Info.KeyData == GDEItemKeys.Enemy_S2_MainBoss_1_0)
				{
					return enemy.Ai as AI_S2_MainBoss_1_0;
				}
			}
			return null;
		}
	}

	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		if (LeftAI.PT == 3)
		{
			if (BChar.BuffFind(GDEItemKeys.Buff_B_Common_Rest))
			{
				BChar.BuffReturn(GDEItemKeys.Buff_B_Common_Rest).SelfDestroy();
			}
			return 0;
		}
		return base.SpeedChange(skill, ActionCount, OriginSpeed);
	}

	public override Skill SkillSelect(int ActionCount)
	{
		if (LeftAI.PT == 3)
		{
			return null;
		}
		return BChar.Skills[LeftAI.PT];
	}

	public override List<BattleChar> TargetSelect(Skill SelectedSkill)
	{
		if (LeftAI.PT == 0 && !LeftAI.PT0Target[0].IsDead)
		{
			return LeftAI.PT0Target;
		}
		return base.TargetSelect(SelectedSkill);
	}
}
