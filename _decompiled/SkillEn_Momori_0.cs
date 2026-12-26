using GameDataEditor;

public class SkillEn_Momori_0 : Skill_Extended, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		APChange = 0;
	}

	public override void HandInit()
	{
		base.HandInit();
		APChange = 0;
	}

	public override void UsedDeckInit()
	{
		base.UsedDeckInit();
		APChange = 0;
	}

	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP >= 1)
		{
			return true;
		}
		return false;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (skill.MySkill.KeyID == GDEItemKeys.Skill_S_Momori_P)
		{
			APChange--;
		}
	}
}
