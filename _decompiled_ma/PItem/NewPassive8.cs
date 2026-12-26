using GameDataEditor;

namespace PItem;

public class NewPassive8 : PassiveItemBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		ShinyEffect();
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.BuffFind(GDEItemKeys.Buff_B_Neardeath))
			{
				aliveChar.Heal(BattleSystem.instance.DummyChar, 20f, Cri: false);
			}
			else
			{
				aliveChar.Damage(BattleSystem.instance.DummyChar, 3, Cri: false, Pain: true);
			}
		}
	}
}
