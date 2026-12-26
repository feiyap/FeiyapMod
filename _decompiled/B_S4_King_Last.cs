using GameDataEditor;

public class B_S4_King_Last : Buff, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		PlusStat.Stun = true;
	}

	public override void BuffOneAwake()
	{
		base.BuffOneAwake();
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_S4_King_LastAttack_0, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (!aliveChar.BuffFind(GDEItemKeys.Buff_B_S4_King_P2_Last))
			{
				aliveChar.BuffAdd(GDEItemKeys.Buff_B_S4_King_P2_Last, BChar, hide: false, 999);
			}
		}
	}

	public void Turn()
	{
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_S4_King_LastAttack_0, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
	}
}
