using I2.Loc;

public class B_LastResistance : Buff, IP_HPChange
{
	public void HPChange(BattleChar Char, bool Healed)
	{
		if (Char.HP <= 0)
		{
			Char.HP = 1;
			Char.IsDead = false;
			EffectView.SimpleTextout(Char.GetPos(), ScriptLocalization.UI_Battle.Endure, Localposition: true);
			SelfDestroy();
		}
	}
}
