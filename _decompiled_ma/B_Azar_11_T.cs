using GameDataEditor;

public class B_Azar_11_T : Buff
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		foreach (Skill skill in BChar.MyTeam.Skills)
		{
			if ((skill.TargetDamage >= 1 || skill.TargetHeal >= 1) && skill.AP == 0 && skill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Azar_11_Ex) == null)
			{
				skill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Azar_11_Ex));
			}
		}
	}
}
