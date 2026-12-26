using GameDataEditor;

namespace PItem;

public class ThornStem : PassiveItemBase, IP_BuffAdd
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (!BuffTaker.Info.Ally && addedbuff.PlusStat.Stun && !BuffTaker.BuffFind(GDEItemKeys.Buff_B_ThornStem))
		{
			ShinyEffect();
			BuffTaker.BuffAdd(GDEItemKeys.Buff_B_ThornStem, BuffUser, hide: false, 999);
		}
	}
}
