public class B_Torch_Bonus : Buff, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (skill.Master == BChar)
		{
			BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(skill.Master, skill.CloneSkill(Perfect: true, skill.Master), Debuff: false, Quick: false, UseButton: false));
			SelfDestroy();
		}
	}
}
