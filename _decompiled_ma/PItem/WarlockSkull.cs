using GameDataEditor;

namespace PItem;

public class WarlockSkull : PassiveItemBase, IP_BattleStart_Ones, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BattleStart(BattleSystem Ins)
	{
		if (Ins.FogTurn > 1)
		{
			Ins.FogTurn /= 2;
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public void Turn()
	{
		if (!(BattleSystem.instance != null) || BattleSystem.instance.FogTurn > BattleSystem.instance.TurnNum)
		{
			return;
		}
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (!enemy.BuffFind(GDEItemKeys.Buff_B_WarlockSkull))
			{
				ShinyEffect();
				enemy.BuffAdd(GDEItemKeys.Buff_B_WarlockSkull, BattleSystem.instance.DummyChar);
			}
		}
	}
}
