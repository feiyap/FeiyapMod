using GameDataEditor;

public class S_Hein_14 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)((float)BChar.GetStat.maxhp * 0.25f)).ToString());
	}

	public override void SkillUseHand(BattleChar Target)
	{
		base.SkillUseHand(Target);
		BChar.Damage(BChar, (int)((float)BChar.GetStat.maxhp * 0.25f), Cri: false, Pain: true, NOEFFECT: true);
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Hein_14, BChar);
		skill.AutoDelete = 1;
		skill.isExcept = true;
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		SkillBasePlus.Target_BaseDMG = (int)((float)BChar.GetStat.maxhp * 0.25f);
	}
}
