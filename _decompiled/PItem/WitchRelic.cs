using GameDataEditor;

namespace PItem;

public class WitchRelic : PassiveItemBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		Buff buff = BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd(GDEItemKeys.Buff_B_WitchRelic, BattleSystem.instance.AllyTeam.LucyAlly);
		if (buff != null && buff is B_WitchRelic { Main: null } b_WitchRelic)
		{
			b_WitchRelic.Main = this;
		}
	}
}
