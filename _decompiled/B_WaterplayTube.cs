public class B_WaterplayTube : Buff
{
	public override void Init()
	{
		base.Init();
		LucySkillExBuff = (BuffSkillExHand)Skill_Extended.DataToExtended("Ex_WaterplayTube");
	}

	public override bool CanSkillBuffAdd(Skill AddedSkill, int Index)
	{
		if ((AddedSkill.IsDamage || AddedSkill.IsHeal) && AddedSkill.Master == BChar)
		{
			return true;
		}
		return false;
	}
}
