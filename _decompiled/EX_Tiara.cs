public class EX_Tiara : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		SkillBasePlus.Target_BaseHeal = 4;
	}
}
