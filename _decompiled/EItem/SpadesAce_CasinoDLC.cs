using System.Linq;
using GameDataEditor;

namespace EItem;

public class SpadesAce_CasinoDLC : EquipBase, IP_BuffAdd
{
	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (BuffUser == BChar && !BuffTaker.NullCheck() && addedbuff.BuffData.Debuff && !addedbuff.BuffExtended.Any((Buff_Ex b) => b.BuffExKey == "SpadesAce_BuffEx"))
		{
			SpadesAce_BuffEx spadesAce_BuffEx = new SpadesAce_BuffEx();
			if (addedbuff.PlusStat.Stun)
			{
				spadesAce_BuffEx.PlusStat.crihit = 40;
				spadesAce_BuffEx.PlusStat.DMGTaken = 20f;
			}
			else if (addedbuff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
			{
				spadesAce_BuffEx.PlusStat.crihit = 10;
				spadesAce_BuffEx.PlusStat.DMGTaken = 10f;
			}
			else
			{
				spadesAce_BuffEx.PlusStat.crihit = 5;
			}
			addedbuff.AddBuffEx(spadesAce_BuffEx);
		}
	}

	public override void Init()
	{
		base.Init();
		PlusPerStat.MaxHP = 40;
		PlusStat.HIT_CC = 10f;
		OnePassive = true;
	}
}
