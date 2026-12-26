using GameDataEditor;

public class B_Control_10_S : Buff
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		foreach (BattleChar aliveChar in BChar.BattleInfo.EnemyTeam.AliveChars)
		{
			if (!aliveChar.BuffFind(GDEItemKeys.Buff_B_Control_10_T))
			{
				aliveChar.BuffAdd(GDEItemKeys.Buff_B_Control_10_T, BChar);
			}
		}
	}

	public override void SelfdestroyPlus()
	{
		foreach (BattleChar aliveChar in BChar.BattleInfo.EnemyTeam.AliveChars)
		{
			aliveChar.BuffRemove(GDEItemKeys.Buff_B_Control_10_T);
		}
		base.SelfdestroyPlus();
	}
}
