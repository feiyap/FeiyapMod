namespace PItem;

public class HealingHourglass : PassiveItemBase, IP_WaitButton
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void UseWaitButton()
	{
		BattleSystem.instance.AllyTeam.FindChar_LowHP().Heal(BattleSystem.instance.DummyChar, 2f, Cri: false, Force: true);
	}
}
