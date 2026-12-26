using GameDataEditor;

namespace PItem;

public class PM_Mana_0 : PassiveItemBase, IP_BuffAdd
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (BuffTaker.Info.Ally && addedbuff.BuffData.Key == GDEItemKeys.Buff_B_Neardeath)
		{
			BattleSystem.instance.AllyTeam.AP += 2;
			BattleSystem.instance.AllyTeam.Draw();
			ShinyEffect();
		}
	}
}
