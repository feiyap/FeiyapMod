public class B_Markofdeath_Ex : BuffSkillExHand
{
	private bool flag;

	public override void Init()
	{
		base.Init();
		PlusSkillPerFinal.Damage = 80;
		PlusSkillPerFinal.Heal = 80;
	}
}
