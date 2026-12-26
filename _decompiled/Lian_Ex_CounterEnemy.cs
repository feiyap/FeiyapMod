public class Lian_Ex_CounterEnemy : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		SkillBasePlus.Target_BaseDMG = -(int)Misc.PerToNum(MySkill.TargetDamage, 35f);
		PlusSkillStat.Weak = true;
	}
}
