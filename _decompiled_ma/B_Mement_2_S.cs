using GameDataEditor;

public class B_Mement_2_S : Buff
{
	public override void Init()
	{
		base.Init();
		LucyAllAlly = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (!aliveChar.BuffFind(GDEItemKeys.Buff_B_Mement_2_S_0))
			{
				(aliveChar.BuffAdd(GDEItemKeys.Buff_B_Mement_2_S_0, BChar) as B_Mement_2_S_0).Mainbuff = this;
			}
		}
	}
}
