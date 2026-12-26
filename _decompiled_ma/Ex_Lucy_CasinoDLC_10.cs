public class Ex_Lucy_CasinoDLC_10 : Skill_Extended
{
	public int num;

	private int count;

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		count++;
		if (count >= 5)
		{
			count = 0;
			if (num == 0)
			{
				MySkill.isExcept = true;
				MySkill.Delete();
				SelfDestroy();
			}
			else
			{
				BuffIconStackNum = num;
			}
		}
	}
}
