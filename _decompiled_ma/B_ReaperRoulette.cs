using GameDataEditor;

public class B_ReaperRoulette : Buff, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		LucySkillExBuff = Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Ex_ReaperRoulette) as BuffSkillExHand;
	}

	public override bool CanSkillBuffAdd(Skill AddedSkill, int Index)
	{
		if (AddedSkill.IsDamage || AddedSkill.IsHeal)
		{
			return true;
		}
		return false;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		SelfDestroy();
	}
}
