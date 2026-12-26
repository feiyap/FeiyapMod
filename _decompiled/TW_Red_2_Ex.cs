public class TW_Red_2_Ex : Skill_Extended
{
	public override void Init()
	{
		CanMultyStack = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (MySkill.GetIsSkillinDeck || MySkill.GetIsSkillinUsedDeck)
		{
			APChange = 2;
		}
		else
		{
			APChange = 0;
		}
	}
}
