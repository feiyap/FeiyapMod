public class SkillEn_Lian_0_0 : BuffSkillExHand
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		APChange = 0;
		if (MySkill.Counting >= 1)
		{
			APChange = -2;
		}
	}
}
