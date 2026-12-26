using GameDataEditor;

namespace PItem;

public class MagicBerry : PassiveItemBase, IP_PlayerTurn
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
			if (!aliveChar.BuffFind(GDEItemKeys.Buff_B_MagicBerry))
			{
				aliveChar.BuffAdd(GDEItemKeys.Buff_B_MagicBerry, BattleSystem.instance.DummyChar);
				flag = true;
			}
		}
		if (flag)
		{
			ShinyEffect();
		}
	}
}
