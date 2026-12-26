using GameDataEditor;

namespace PItem;

public class AlphaBullet : PassiveItemBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum >= 2)
		{
			ShinyEffect();
			BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd(GDEItemKeys.Buff_B_AlphaBullet, BattleSystem.instance.AllyTeam.LucyAlly);
		}
	}
}
