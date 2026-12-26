namespace PItem;

public class ChaosHourglass : PassiveItemBase, IP_PlayerTurn_1, IP_SkillUseHand_Team
{
	public bool Trigger;

	public override void Init()
	{
		PlusStat.PlusDiscard = -1;
		PlusStat.spd = -1;
		base.Init();
	}

	public override void FixedUpdate()
	{
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.ExtendedFind("Extended_ChaosHourglass") == null)
			{
				Extended_ChaosHourglass extended = new Extended_ChaosHourglass
				{
					MyItem = this
				};
				skill.ExtendedAdd(extended);
			}
		}
	}

	public void Turn1()
	{
		ShinyEffect();
		Trigger = true;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (!skill.ForceAction && !skill.BasicSkill)
		{
			Trigger = false;
		}
	}
}
