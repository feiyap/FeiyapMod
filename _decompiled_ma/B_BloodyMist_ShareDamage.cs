using GameDataEditor;

public class B_BloodyMist_ShareDamage : Buff
{
	public override void Init()
	{
		base.Init();
	}

	public override void BuffOneAwake()
	{
		base.BuffOneAwake();
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.Info.KeyData != GDEItemKeys.Character_Phoenix)
			{
				aliveChar.BuffAdd(GDEItemKeys.Buff_B_BloodyMist_ShareDamage_Ally, aliveChar);
			}
		}
	}
}
