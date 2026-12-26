using GameDataEditor;

public class B_LBossFirst_Phase1EndBarriar : Buff, IP_HPChange, IP_PlayerTurn
{
	public B_LBossFirst_P MainB
	{
		get
		{
			if (BChar.BuffReturn(GDEItemKeys.Buff_B_LBossFirst_P) != null)
			{
				return BChar.BuffReturn(GDEItemKeys.Buff_B_LBossFirst_P) as B_LBossFirst_P;
			}
			return null;
		}
	}

	public override void Init()
	{
		base.Init();
		PlusStat.invincibility = true;
	}

	public override void BuffOneAwake()
	{
		if (MainB.Phase == 1)
		{
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LbossFirst_NextPhase_Lucy, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
		}
		else if (MainB.Phase == 2)
		{
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LbossFirst_NextPhase_LucyP2, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
		}
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (BChar.Info.Hp < 1)
		{
			BChar.Info.Hp = 1;
		}
	}

	public void Turn()
	{
		string Phase = "";
		if (MainB.Phase == 1)
		{
			Phase = GDEItemKeys.Skill_S_LbossFirst_NextPhase_Lucy;
		}
		else if (MainB.Phase == 2)
		{
			Phase = GDEItemKeys.Skill_S_LbossFirst_NextPhase_LucyP2;
		}
		if (BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a.MySkill.KeyID == Phase) == null)
		{
			if (MainB.Phase == 1)
			{
				BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LbossFirst_NextPhase_Lucy, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
			}
			else if (MainB.Phase == 2)
			{
				BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LbossFirst_NextPhase_LucyP2, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
			}
		}
	}
}
