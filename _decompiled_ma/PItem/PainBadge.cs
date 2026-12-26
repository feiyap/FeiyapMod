using GameDataEditor;

namespace PItem;

public class PainBadge : PassiveItemBase, IP_BuffRemove
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BuffRemove(BattleChar buffMaster, Buff buff)
	{
		if (buffMaster.Info.Ally && buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
		{
			ShinyEffect();
			buffMaster.Heal(BattleSystem.instance.DummyChar, 4f, Cri: false);
		}
	}
}
