using System.Collections;
using I2.Loc;

namespace Curse;

public class Curse_loss_of_will : EquipCurse, IP_HPChange
{
	public void HPChange(BattleChar Char, bool Healed)
	{
		BattleSystem.DelayInputAfter(Dead(Char));
	}

	public static IEnumerator Dead(BattleChar Char)
	{
		if (Char.HP <= 0)
		{
			Char.SimpleTextOut(ScriptLocalization.UI_Battle.instantdeath);
			Char.Dead();
		}
		yield return null;
	}
}
