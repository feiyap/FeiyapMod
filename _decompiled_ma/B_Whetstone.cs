using GameDataEditor;

public class B_Whetstone : Buff, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			bool flag = false;
			foreach (Skill_Extended allExtended in skill.AllExtendeds)
			{
				if (allExtended is Whetstone_Ex)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
			Whetstone_Ex whetstone_Ex = Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Whetstone_Ex) as Whetstone_Ex;
			skill.ExtendedAdd(whetstone_Ex);
			whetstone_Ex.Mainbuff = this;
		}
	}

	public void SKillUseHand_Team(Skill skill)
	{
		foreach (Skill_Extended allExtended in skill.AllExtendeds)
		{
			if (allExtended is Whetstone_Ex)
			{
				(allExtended as Whetstone_Ex).ChoiceSkill = true;
				break;
			}
		}
		SelfDestroy();
	}
}
