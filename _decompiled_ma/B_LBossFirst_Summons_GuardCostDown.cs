using GameDataEditor;

public class B_LBossFirst_Summons_GuardCostDown : Buff
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		bool flag = false;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i].MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_Block)
			{
				flag = true;
			}
			else if (flag)
			{
				if (BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind_DataName(GDEItemKeys.SkillExtended_B_LBossFirst_Summons_GuardDownManaUp) == null)
				{
					(BattleSystem.instance.AllyTeam.Skills[i].ExtendedAdd(GDEItemKeys.SkillExtended_B_LBossFirst_Summons_GuardDownManaUp) as B_LBossFirst_Summons_GuardManaUp_Ex).Mainbchar = BChar;
				}
			}
			else if (BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind_DataName(GDEItemKeys.SkillExtended_B_LBossFirst_Summons_GuardDownManaUp) != null)
			{
				(BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind_DataName(GDEItemKeys.SkillExtended_B_LBossFirst_Summons_GuardDownManaUp) as B_LBossFirst_Summons_GuardManaUp_Ex).DestroySent = true;
			}
		}
	}
}
