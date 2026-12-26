using GameDataEditor;

public class B_Control_10_T : Buff, IP_DamageTake
{
	public bool flag;

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		flag = false;
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (flag || Dmg < 1)
		{
			return;
		}
		flag = true;
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			if (aliveChar != BChar && aliveChar.BuffFind(GDEItemKeys.Buff_B_Control_P))
			{
				if (aliveChar.BuffFind(GDEItemKeys.Buff_B_Control_10_T))
				{
					(aliveChar.BuffReturn(GDEItemKeys.Buff_B_Control_10_T) as B_Control_10_T).flag = true;
				}
				aliveChar.Damage(User, Dmg / 2, Cri: false);
			}
		}
	}
}
