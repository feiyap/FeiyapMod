public class Extended_Defult : Skill_Extended
{
	public override void FixedUpdate()
	{
		if (MySkill.BasicSkill)
		{
			MySkill.NotCount = true;
		}
	}
}
