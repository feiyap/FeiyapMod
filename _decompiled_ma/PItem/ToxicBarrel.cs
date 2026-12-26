using GameDataEditor;

namespace PItem;

public class ToxicBarrel : PassiveItemBase, IP_BuffUpdate
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BuffUpdate(Buff MyBuff)
	{
		if (!MyBuff.BChar.Info.Ally && MyBuff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT && MyBuff.BuffExtended.Find((Buff_Ex a) => a.BuffExKey == "ToxicBarrel_BuffEx") == null)
		{
			MyBuff.AddBuffEx(new ToxicBarrel_BuffEx());
		}
	}
}
