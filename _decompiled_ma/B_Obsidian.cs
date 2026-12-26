using GameDataEditor;

public class B_Obsidian : Buff
{
	public override void Init()
	{
		base.Init();
		LucySkillExBuff = Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Obsidian_Ex) as BuffSkillExHand;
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
