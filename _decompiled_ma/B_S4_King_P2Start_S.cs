using GameDataEditor;

public class B_S4_King_P2Start_S : Buff, IP_TurnEnd, IP_PlayerTurn
{
	private int TurnNum;

	public override void Init()
	{
		base.Init();
		PlusStat.invincibility = true;
	}

	public void TurnEnd()
	{
		if (BattleSystem.instance.EnemyList.Count == 1)
		{
			SelfDestroy();
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public void Turn()
	{
		if (BattleSystem.instance.EnemyList.Count == 1)
		{
			SelfDestroy();
			return;
		}
		int num = 2;
		for (int i = 0; i < num + TurnNum; i++)
		{
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_S4_King_P2Start_1, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
		}
		TurnNum++;
	}
}
