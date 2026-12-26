using GameDataEditor;

public class S4_King_Ex_0 : Skill_Extended, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		NoClone = true;
	}

	public override void SkillUseHand(BattleChar Target)
	{
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy.Boss)
			{
				enemy.BuffAdd(GDEItemKeys.Buff_B_S4_King_P_0, enemy);
			}
		}
		SKillUseHand_Team(null);
		MySkill.Except();
	}

	public void SKillUseHand_Team(Skill skill)
	{
		int num = 0;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i] == MySkill)
			{
				num = i;
			}
		}
		SelfDestroy();
		try
		{
			bool flag = false;
			foreach (Skill skill2 in BattleSystem.instance.AllyTeam.Skills)
			{
				if (skill2 != MySkill && skill2.ExtendedFind_DataName(GDEItemKeys.SkillExtended_S4_King_Ex_0) != null)
				{
					flag = true;
					break;
				}
			}
			if (!flag && num + 1 <= BattleSystem.instance.AllyTeam.Skills.Count)
			{
				BattleSystem.instance.AllyTeam.Skills[num + 1].ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_S4_King_Ex_0));
			}
		}
		catch
		{
		}
	}
}
