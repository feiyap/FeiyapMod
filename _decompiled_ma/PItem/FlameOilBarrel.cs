using GameDataEditor;

namespace PItem;

public class FlameOilBarrel : PassiveItemBase, IP_BuffUpdate
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BuffUpdate(Buff MyBuff)
	{
		if (!MyBuff.BChar.Info.Ally && MyBuff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff && MyBuff.BuffExtended.Find((Buff_Ex a) => a.BuffExKey == "FlameOilBarrel_BuffEx") == null)
		{
			MyBuff.AddBuffEx(new FlameOilBarrel_BuffEx());
		}
	}
}
