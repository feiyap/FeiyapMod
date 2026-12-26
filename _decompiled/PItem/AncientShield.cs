namespace PItem;

public class AncientShield : PassiveItemBase, IP_BattleStart_Ones
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BattleStart(BattleSystem Ins)
	{
		ShinyEffect();
		Ins.AllyTeam.partybarrier.BarrierHP += 7 + 2 * PlayData.TSavedata.StageNum;
		base.Deactiveitem = true;
	}
}
