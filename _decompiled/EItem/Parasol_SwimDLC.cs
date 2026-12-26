using GameDataEditor;

namespace EItem;

public class Parasol_SwimDLC : EquipBase, IP_BuffAddAfter
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 15;
		PlusStat.HIT_DEBUFF = 20f;
		PlusStat.HIT_DOT = 20f;
	}

	public void BuffaddedAfter(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff, StackBuff stackBuff)
	{
		if (BuffUser == BChar && !BuffTaker.Info.Ally && addedbuff.BuffData.Debuff && stackBuff.RemainTime > 0 && (addedbuff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_Debuff || addedbuff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT))
		{
			stackBuff.RemainTime++;
		}
	}
}
