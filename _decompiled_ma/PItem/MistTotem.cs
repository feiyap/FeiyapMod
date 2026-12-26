using GameDataEditor;

namespace PItem;

public class MistTotem : PassiveItemBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum != BattleSystem.instance.FogTurn)
		{
			return;
		}
		ShinyEffect();
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.HP < aliveChar.Recovery)
			{
				int num = aliveChar.Recovery - aliveChar.HP;
				aliveChar.Heal(BattleSystem.instance.DummyChar, num, Cri: false);
			}
			aliveChar.BuffAdd(GDEItemKeys.Buff_B_MistTotem, BattleSystem.instance.DummyChar, hide: true);
		}
	}
}
