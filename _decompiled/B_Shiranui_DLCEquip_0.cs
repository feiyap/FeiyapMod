public class B_Shiranui_DLCEquip_0 : Buff
{
	public override void Init()
	{
		base.Init();
		LucySkillExBuff = (BuffSkillExHand)Skill_Extended.DataToExtended("Ex_Shiranui_DLCEquip_0");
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
