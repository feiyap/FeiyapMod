using GameDataEditor;

public class B_LBossFirst_P_Blast : Buff, IP_SkillUseHand_Team, IP_PlayerTurn
{
	public void SKillUseHand_Team(Skill skill)
	{
		if (SaveManager.Difficalty == 2 && !skill.Master.IsLucy && !skill.IsCreatedInBattle && !BChar.BuffFind(GDEItemKeys.Buff_B_LBossFirst_P_Blast_buff))
		{
			for (int i = 0; i < 6; i++)
			{
				BChar.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_P_Blast_buff, BChar);
			}
		}
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum % 3 == 2)
		{
			BattleSystem.DelayInput(BattleSystem.instance.ForceAction(BChar.Skills[1], BChar, UseButton: false, Debuff: false, Quick: false));
		}
	}
}
