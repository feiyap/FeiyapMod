using GameDataEditor;

public class B_WaterMelon_SwimDLC : Buff
{
	public int Count;

	public override void Init()
	{
		base.Init();
		LucySkillExBuff = (BuffSkillExHand)Skill_Extended.DataToExtended("Ex_WaterMelon_SwimDLC");
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", Count.ToString());
	}

	public override bool CanSkillBuffAdd(Skill AddedSkill, int Index)
	{
		if (AddedSkill.IsDamage && AddedSkill.Master == BChar && (AddedSkill.TargetTypeKey == GDEItemKeys.s_targettype_all_enemy || AddedSkill.TargetTypeKey == GDEItemKeys.s_targettype_enemy || AddedSkill.TargetTypeKey == GDEItemKeys.s_targettype_enemy_PlusRandom || AddedSkill.TargetTypeKey == GDEItemKeys.s_targettype_random_enemy))
		{
			return true;
		}
		return false;
	}
}
