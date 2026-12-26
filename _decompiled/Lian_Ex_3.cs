public class Lian_Ex_3 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		APChange = -1;
		MySkill.Counting = 2;
		MySkill.isExcept = true;
	}
}
