using GameDataEditor;

public class B_Control_11_T : Buff, IP_SpecialEnemyTargetSelect
{
	public bool SpecialEnemyTargetSelect(Skill skill, BattleEnemy Target)
	{
		if (Target.BuffFind(GDEItemKeys.Buff_B_Control_P) || Target.GetBuffs(BattleChar.GETBUFFTYPE.CC, IsDisable: false).Count != 0)
		{
			return true;
		}
		return false;
	}
}
