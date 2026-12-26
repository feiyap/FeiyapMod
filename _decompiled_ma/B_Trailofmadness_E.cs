using GameDataEditor;

public class B_Trailofmadness_E : Buff, IP_DamageTake
{
	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (BChar.HP < Dmg && !BattleSystem.instance.AllyTeam.LucyChar.IsDead)
		{
			if (!BattleSystem.instance.AllyTeam.LucyChar.BuffFind(GDEItemKeys.Buff_B_Trailofmadness_Ally))
			{
				(BattleSystem.instance.AllyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_Trailofmadness_Ally, BattleSystem.instance.AllyTeam.LucyChar) as B_Trailofmadness_Ally).PlusValue = Dmg - BChar.HP;
			}
			else
			{
				(BattleSystem.instance.AllyTeam.LucyChar.BuffReturn(GDEItemKeys.Buff_B_Trailofmadness_Ally) as B_Trailofmadness_Ally).PlusValue += Dmg - BChar.HP;
			}
		}
	}
}
