using GameDataEditor;

public class B_BunnyHeadband_Damage : Buff
{
	public override void Init()
	{
		base.Init();
		LucySkillExBuff = (BuffSkillExHand)Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Ex_BunnyBand_Damage);
	}

	public override bool CanSkillBuffAdd(Skill AddedSkill, int Index)
	{
		if (AddedSkill.Master == BChar && AddedSkill.IsDamage)
		{
			return true;
		}
		return false;
	}
}
