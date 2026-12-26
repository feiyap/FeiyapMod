namespace EItem;

public class SweetPotato_0 : EquipBase, IP_BattleEnd
{
	public void BattleEnd()
	{
		BChar.Heal(BChar, Misc.PerToNum(BChar.GetStat.maxhp, 20f), Cri: false, Force: true);
	}

	public override void Init()
	{
		base.Init();
		PlusStat.maxhp = 10;
	}
}
