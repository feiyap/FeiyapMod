using Curse;
using GameDataEditor;

public class B_CursedMob_4 : B_CursedMob, IP_TurnEnd
{
	public override void Init()
	{
		base.Init();
		BChar.Info.Name = "<color=red>" + new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_CursedMob_4).Name + " " + BChar.Info.Name + "</color>";
	}

	public void TurnEnd()
	{
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.HP <= 0)
			{
				BattleSystem.DelayInputAfter(Curse_loss_of_will.Dead(aliveChar));
			}
		}
	}
}
