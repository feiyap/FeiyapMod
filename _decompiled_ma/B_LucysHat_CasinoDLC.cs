using GameDataEditor;

public class B_LucysHat_CasinoDLC : Buff
{
	public override void Init()
	{
		base.Init();
		LucySkillExBuff = (BuffSkillExHand)Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Ex_LucysHat_CasinoDLC);
	}

	public override bool CanSkillBuffAdd(Skill AddedSkill, int Index)
	{
		if (AddedSkill.Master == BChar && (AddedSkill.IsDamage || AddedSkill.IsHeal))
		{
			return true;
		}
		return false;
	}
}
