namespace EItem;

public class RepotersFootprint : EquipBase, IP_TurnEnd
{
	public override void Init()
	{
		PlusStat.maxhp = 5;
		PlusStat.RES_CC = 25f;
		PlusStat.spd = 1;
		PlusStat.HIT_DEBUFF = 15f;
		base.Init();
	}

	public void TurnEnd()
	{
		if (!(BChar is BattleAlly))
		{
			return;
		}
		BattleAlly battleAlly = BChar as BattleAlly;
		if (battleAlly.HP < battleAlly.Recovery)
		{
			int num = battleAlly.Recovery - battleAlly.HP;
			int num2 = (int)Misc.PerToNum(battleAlly.GetStat.maxhp, 15f);
			if (num2 > num)
			{
				num2 = num;
			}
			battleAlly.Heal(BattleSystem.instance.DummyChar, num2, Cri: false);
		}
	}
}
