public class Extended_HolySwordKarsaga : Skill_Extended
{
	public int Stack;

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		BuffIconStackNum = Stack;
		PlusSkillPerFinal.Damage = 30 * Stack;
		PlusSkillPerFinal.Heal = 30 * Stack;
	}
}
