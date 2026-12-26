public class B_Hein_S_6 : Buff, IP_SkillUseHand_Team
{
	public override bool UseSkillBuff(Skill MySkill)
	{
		if (MySkill.MySkill.UseAp <= 2)
		{
			return true;
		}
		return false;
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)((float)BChar.GetStat.maxhp * 0.25f)).ToString()).Replace("&b", ((int)((float)BChar.GetStat.maxhp * 0.5f)).ToString());
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (skill.MySkill.UseAp <= 2 && skill.Master == BChar)
		{
			BChar.Damage(BChar, (int)((float)BChar.GetStat.maxhp * 0.25f), Cri: false, Pain: true);
			BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(skill.Master, skill.CloneSkill(Perfect: true, skill.Master), Debuff: false, Quick: false, UseButton: false));
			SelfDestroy();
		}
	}
}
