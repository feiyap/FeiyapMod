using GameDataEditor;

public class B_LBossFirst_Summons_ManaUp : Buff
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i].NotCount && BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind_DataName(GDEItemKeys.SkillExtended_B_LBossFirst_Summons_ManaUp_Ex) == null)
			{
				(BattleSystem.instance.AllyTeam.Skills[i].ExtendedAdd(GDEItemKeys.SkillExtended_B_LBossFirst_Summons_ManaUp_Ex) as B_LBossFirst_Summons_ManaUp_Ex).Mainbchar = BChar;
			}
		}
	}
}
