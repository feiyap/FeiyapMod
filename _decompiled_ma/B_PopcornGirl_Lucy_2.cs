public class B_PopcornGirl_Lucy_2 : Buff
{
	public override void Init()
	{
		base.Init();
		LucySkillExBuff = (BuffSkillExHand)Skill_Extended.DataToExtended("Ex_PopcornGirl_Lucy_2");
	}

	public override bool CanSkillBuffAdd(Skill AddedSkill, int Index)
	{
		if (AddedSkill.IsDamage || AddedSkill.IsHeal)
		{
			return true;
		}
		return false;
	}
}
