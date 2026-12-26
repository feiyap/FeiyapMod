namespace EItem;

public class SweetPotato_1 : EquipBase, IP_BattleEnd
{
	public void BattleEnd()
	{
		BChar.Heal(BChar, Misc.PerToNum(BChar.GetStat.maxhp, 30f), Cri: false, Force: true);
	}

	public override void Init()
	{
		base.Init();
		PlusStat.maxhp = 13;
	}
}
