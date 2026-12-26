using GameDataEditor;

public class B_TheLight_3_S : Buff, IP_DamageTake
{
	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (Dmg >= 1 && User.Info.Ally != BChar.Info.Ally && !NODEF)
		{
			if (User.BuffFind(GDEItemKeys.Buff_TheLight_P_0))
			{
				User.Damage(BChar, 2, Cri: false, Pain: true);
			}
			else
			{
				User.Damage(BChar, 8, Cri: false, Pain: true);
			}
			SelfStackDestroy();
		}
	}
}
