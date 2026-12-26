using GameDataEditor;

public class P_Prime : Passive_Char, IP_Healed
{
	public override void Init()
	{
		base.Init();
	}

	public void Healed(BattleChar Healer, BattleChar HealedChar, int HealNum, bool Cri, int OverHeal)
	{
		if (HealedChar.Info.KeyData != GDEItemKeys.Character_Phoenix && OverHeal >= 1)
		{
			HealedChar.BuffAdd(GDEItemKeys.Buff_B_Prime_P_0, BChar);
			HealedChar.BuffReturn(GDEItemKeys.Buff_B_Prime_P_0).BarrierHP += (int)Misc.PerToNum(OverHeal, 66f);
		}
	}
}
