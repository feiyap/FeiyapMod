using System.Linq;

namespace PItem;

public class BlackFlag : PassiveItemBase, IP_BuffUpdate
{
	public void BuffUpdate(Buff MyBuff)
	{
		if (!MyBuff.BChar.Info.Ally && MyBuff.BuffData.TauntStat && !MyBuff.BuffExtended.Any((Buff_Ex b) => b.BuffExKey == "BlackFlag_Ex"))
		{
			MyBuff.AddBuffEx(new BlackFlag_Ex());
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}
}
