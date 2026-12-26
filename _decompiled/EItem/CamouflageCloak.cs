using GameDataEditor;

namespace EItem;

public class CamouflageCloak : EquipBase, IP_BattleStart_Ones
{
	public void BattleStart(BattleSystem Ins)
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_CamouflageCloak, BChar);
	}

	public override void Init()
	{
		base.Init();
		PlusStat.dod = 10f;
		PlusStat.hit = 5f;
		PlusStat.HIT_DEBUFF = 10f;
		PlusStat.RES_DOT = 10f;
	}
}
