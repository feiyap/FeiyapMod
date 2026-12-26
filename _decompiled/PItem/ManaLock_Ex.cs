namespace PItem;

public class ManaLock_Ex : Skill_Extended
{
	private int num;

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!MySkill.GetIsSkillinHand)
		{
			SelfDestroy();
			return;
		}
		num++;
		if (num == 4)
		{
			num = 0;
			if (MySkill.AP - APChange >= 4)
			{
				APChange = -(MySkill.AP - APChange - 3);
			}
			else
			{
				APChange = 0;
			}
		}
	}
}
