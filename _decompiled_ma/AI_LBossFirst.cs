using System.Collections.Generic;
using GameDataEditor;

public class AI_LBossFirst : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		if (BattleEvent_LBFirst.MainP.Phase == 1)
		{
			if (BattleSystem.instance.TurnNum % 3 == 1)
			{
				if (ActionCount == 0)
				{
					return BChar.Skills[2];
				}
				return BChar.Skills[0];
			}
			if (BattleSystem.instance.TurnNum % 3 == 2)
			{
				if (ActionCount == 0)
				{
					return BChar.Skills[2];
				}
				return BChar.Skills[3];
			}
			if (BattleSystem.instance.TurnNum % 3 == 0)
			{
				if (ActionCount == 0)
				{
					return BChar.Skills[0];
				}
				return BChar.Skills[4];
			}
		}
		else if (BattleEvent_LBFirst.MainP.Phase == 2)
		{
			if (ActionCount == 1)
			{
				return BChar.Skills[6];
			}
			if (BattleSystem.instance.TurnNum % 3 == 0)
			{
				return BChar.Skills[0];
			}
			if (BattleSystem.instance.TurnNum % 3 == 2)
			{
				return BChar.Skills[2];
			}
			if (BattleSystem.instance.TurnNum % 3 == 1)
			{
				return BChar.Skills[3];
			}
		}
		if (BattleEvent_LBFirst.MainP.Phase == 3)
		{
			if (ActionCount == 1)
			{
				return null;
			}
			if (BChar.BuffFind("B_LBossFirst_P"))
			{
				int num = (BChar.BuffReturn("B_LBossFirst_P") as B_LBossFirst_P).Phase3AttackSkill;
				if (SaveManager.Difficalty == 2)
				{
					num = 2;
				}
				for (int i = 0; i < num; i++)
				{
					List<BattleChar> list = new List<BattleChar>();
					Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_Phase3_0, BChar, BChar.MyTeam);
					list.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
					BattleSystem.instance.EnemyCastEnqueue(BChar, skill, list, i + 99);
				}
			}
			return BChar.Skills[7];
		}
		return BChar.Skills.Random(BChar.GetRandomClass().SkillSelect);
	}

	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_CutDown || skill.MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_CutUp)
		{
			return 98;
		}
		if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_Phase3_0)
		{
			return 98;
		}
		return base.SpeedChange(skill, ActionCount, OriginSpeed);
	}
}
