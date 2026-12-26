using System.Collections.Generic;
using GameDataEditor;

public class AI_S2_MainBoss_1_0 : AI
{
	public int PT = -1;

	public List<BattleChar> PT0Target;

	public bool Spa;

	public AI_S2_MainBoss_1_1 RightAI
	{
		get
		{
			foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
			{
				if (enemy.Info.KeyData == GDEItemKeys.Enemy_S2_MainBoss_1_1)
				{
					return enemy.Ai as AI_S2_MainBoss_1_1;
				}
			}
			return null;
		}
	}

	public override int SpeedChange(Skill skill, int ActionCount, int OriginSpeed)
	{
		if (PT == 3)
		{
			foreach (Buff buff in BChar.GetBuffs(BattleChar.GETBUFFTYPE.CC, IsDisable: false))
			{
				buff.SelfDestroy();
			}
			return 0;
		}
		return base.SpeedChange(skill, ActionCount, OriginSpeed);
	}

	public override Skill SkillSelect(int ActionCount)
	{
		if (!Spa && (float)BChar.HP <= Misc.PerToNum(BChar.GetStat.maxhp, 66f))
		{
			Spa = true;
			PT = 3;
			return Skill.TempSkill(GDEItemKeys.Skill_S_S2_Mainboss_1_Left_3, BChar, BChar.MyTeam);
		}
		int num = RandomManager.RandomInt(BChar.GetRandomClass().SkillSelect, 0, 3);
		do
		{
			num = RandomManager.RandomInt(BChar.GetRandomClass().SkillSelect, 0, 3);
		}
		while (PT == num);
		PT = num;
		return BChar.Skills[PT];
	}

	public override List<BattleChar> TargetSelect(Skill SelectedSkill)
	{
		if (PT == 0)
		{
			PT0Target = base.TargetSelect(SelectedSkill);
			return PT0Target;
		}
		return base.TargetSelect(SelectedSkill);
	}
}
