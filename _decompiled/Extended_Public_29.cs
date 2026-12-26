using GameDataEditor;

public class Extended_Public_29 : Skill_Extended, IP_SkillUse_User_After
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&name", BChar.Info.Name);
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void SkillUseAfter(Skill SkillD)
	{
		if (BChar.Recovery == BChar.HP)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Public_29, BChar, BChar.MyTeam);
			skill.isExcept = true;
			skill.AutoDelete = 1;
			BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		}
	}
}
