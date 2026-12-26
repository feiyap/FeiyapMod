using GameDataEditor;

public class B_LBossFirst_Summons_GuardCostUp : Buff
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		bool flag = false;
		for (int num = BattleSystem.instance.AllyTeam.Skills.Count - 1; num >= 0; num--)
		{
			if (BattleSystem.instance.AllyTeam.Skills[num].MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_Block)
			{
				flag = true;
			}
			else if (flag)
			{
				if (BattleSystem.instance.AllyTeam.Skills[num].ExtendedFind_DataName(GDEItemKeys.SkillExtended_B_LBossFirst_Summons_GuardManaUp_Ex) == null)
				{
					(BattleSystem.instance.AllyTeam.Skills[num].ExtendedAdd(GDEItemKeys.SkillExtended_B_LBossFirst_Summons_GuardManaUp_Ex) as B_LBossFirst_Summons_GuardManaUp_Ex).Mainbchar = BChar;
				}
			}
			else if (BattleSystem.instance.AllyTeam.Skills[num].ExtendedFind_DataName(GDEItemKeys.SkillExtended_B_LBossFirst_Summons_GuardManaUp_Ex) != null)
			{
				(BattleSystem.instance.AllyTeam.Skills[num].ExtendedFind_DataName(GDEItemKeys.SkillExtended_B_LBossFirst_Summons_GuardManaUp_Ex) as B_LBossFirst_Summons_GuardManaUp_Ex).DestroySent = true;
			}
		}
	}
}
