namespace PItem;

public class BronzeMotor : PassiveItemBase, IP_SkillUseHand_Team, IP_PlayerTurn, IP_BattleEnd
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		MyItem.IsUseStack = true;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		MyItem.UseStackNum++;
		if (MyItem.UseStackNum >= 6)
		{
			ShinyEffect();
			MyItem.UseStackNum = 6;
		}
		StackStat();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public void Turn()
	{
		MyItem.UseStackNum = 0;
		StackStat();
	}

	public void BattleEnd()
	{
	}

	public void StackStat()
	{
		if (MyItem.UseStackNum >= 6)
		{
			PlusStat.cri = 50f;
		}
		else
		{
			PlusStat.cri = 0f;
		}
	}
}
