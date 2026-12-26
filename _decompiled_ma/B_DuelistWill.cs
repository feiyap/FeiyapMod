using GameDataEditor;
using I2.Loc;

public class B_DuelistWill : Buff, IP_HPChange
{
	public void HPChange(BattleChar Char, bool Healed)
	{
		if (Char.HP <= 0)
		{
			Char.HP = 1;
			Char.IsDead = false;
			EffectView.SimpleTextout(Char.GetPos(), ScriptLocalization.UI_Battle.Endure, Localposition: true);
			SelfDestroy();
			BChar.BuffAdd(GDEItemKeys.Buff_B_DuelistWill_0, BChar);
		}
	}
}
