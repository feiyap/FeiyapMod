using GameDataEditor;

namespace PItem;

public class branche : PassiveItemBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		bool flag = false;
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			if (!aliveChar.BuffFind(GDEItemKeys.Buff_B_branche))
			{
				aliveChar.BuffAdd(GDEItemKeys.Buff_B_branche, BattleSystem.instance.DummyChar);
				flag = true;
			}
		}
		if (flag)
		{
			ShinyEffect();
		}
	}
}
