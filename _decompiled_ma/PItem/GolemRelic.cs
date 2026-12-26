using GameDataEditor;

namespace PItem;

public class GolemRelic : PassiveItemBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		Buff buff = BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd(GDEItemKeys.Buff_B_GolemRelic, BattleSystem.instance.AllyTeam.LucyAlly);
		if (buff != null && buff is B_GolemRelic { Main: null } b_GolemRelic)
		{
			b_GolemRelic.Main = this;
		}
	}
}
