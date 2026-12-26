public class S_ProgramMaster_LucyAttack : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		MySkill.NeverCri = true;
		MySkill.FreeUse = true;
	}
}
