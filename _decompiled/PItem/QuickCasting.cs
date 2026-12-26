namespace PItem;

public class QuickCasting : PassiveItemBase, IP_SkillUseHand_Team, IP_PlayerTurn, IP_BattleStart_Ones
{
	public int TurnNum;

	public void BattleStart(BattleSystem Ins)
	{
		TurnNum = 0;
		base.Deactiveitem = false;
		OnePassive = true;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (!MyItem.Deactivateinbattle && skill.Counting >= 1)
		{
			int num = skill.Counting;
			if (num >= 2)
			{
				num = 2;
			}
			base.Deactiveitem = true;
			ShinyEffect();
			BattleSystem.instance.AllyTeam.Draw(num);
		}
	}

	public void Turn()
	{
		if (MyItem.Deactivateinbattle)
		{
			TurnNum++;
			if (TurnNum >= 2)
			{
				TurnNum = 0;
				base.Deactiveitem = false;
			}
		}
	}
}
