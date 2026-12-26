public class S_Hein_10 : Skill_Extended
{
	public override void FixedUpdate()
	{
		if (BChar.HP <= 0)
		{
			APChange = -99;
		}
		else if (BChar.Recovery > BChar.HP)
		{
			APChange = -1;
		}
		else
		{
			APChange = 0;
		}
		base.FixedUpdate();
	}
}
