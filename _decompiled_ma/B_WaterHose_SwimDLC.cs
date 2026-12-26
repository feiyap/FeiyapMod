using GameDataEditor;

public class B_WaterHose_SwimDLC : Buff, IP_DamageTakeChange_sumoperation, IP_BuffAdd
{
	public float Per => 3 * (base.StackNum - 1);

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (BuffTaker == BChar && !BuffTaker.Info.Ally && addedbuff.BuffData.Debuff && addedbuff.BuffData.Key != BuffData.Key)
		{
			BuffTaker.BuffAdd(GDEItemKeys.Buff_B_WaterHose_SwimDLC, base.Usestate_F);
		}
	}

	public void DamageTakeChange_sumoperation(BattleChar Hit, BattleChar User, int Dmg, bool Cri, ref int PlusDmg, bool NODEF = false, bool NOEFFECT = false, bool Preview = false)
	{
		if (User == base.Usestate_L)
		{
			PlusDmg = (int)((float)Dmg * Per / 100f);
		}
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", base.Usestate_L.Info.Name).Replace("&b", Per.ToString());
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}
}
