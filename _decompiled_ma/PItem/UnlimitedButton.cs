using System.Linq;

namespace PItem;

public class UnlimitedButton : PassiveItemBase, IP_BuffUpdate
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BuffUpdate(Buff MyBuff)
	{
		if (!MyBuff.BChar.Info.Ally && MyBuff.BuffData.Debuff && !MyBuff.BuffExtended.Any((Buff_Ex b) => b.BuffExKey == "UnlimitedButton_Ex"))
		{
			MyBuff.AddBuffEx(new UnlimitedButton_Ex());
		}
	}
}
