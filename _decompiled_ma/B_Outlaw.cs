using GameDataEditor;

public class B_Outlaw : Buff, IP_SkillUseHand_Team, IP_Dead
{
	public void Dead()
	{
		SelfDestroy();
		for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
		{
			BattleSystem.instance.AllyTeam.AliveChars[i].BuffRemove(GDEItemKeys.Buff_B_SR_GunManBoss_P_0, ForceRemove: true);
		}
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", "10");
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (!skill.Master.Info.Ally)
		{
			return;
		}
		for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.AliveChars[i].Info == skill.Master.Info && BattleSystem.instance.AllyTeam.AliveChars[i].BuffFind(GDEItemKeys.Buff_B_SR_GunManBoss_P_0))
			{
				BattleSystem.instance.AllyTeam.AliveChars[i].Damage(BChar, 10, BChar.GetCri());
			}
			BattleSystem.instance.AllyTeam.AliveChars[i].BuffRemove(GDEItemKeys.Buff_B_SR_GunManBoss_P_0, ForceRemove: true);
		}
		if (!skill.Master.IsLucyNoC)
		{
			skill.Master.BuffAdd(GDEItemKeys.Buff_B_SR_GunManBoss_P_0, BChar);
		}
	}
}
