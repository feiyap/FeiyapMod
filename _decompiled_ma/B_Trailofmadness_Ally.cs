using GameDataEditor;

public class B_Trailofmadness_Ally : Buff
{
	public int PlusValue;

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (PlusValue >= 50)
		{
			PlusValue = 50;
		}
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.IsTargetSkill && skill.ExtendedFind("Extended_Trailofmadness") == null)
			{
				Extended_Trailofmadness extended_Trailofmadness = Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Trailofmadness_Ex) as Extended_Trailofmadness;
				extended_Trailofmadness.Mainbuff = this;
				skill.ExtendedAdd(extended_Trailofmadness);
			}
		}
	}
}
