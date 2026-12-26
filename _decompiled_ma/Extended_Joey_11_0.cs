public class Extended_Joey_11_0 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		IsDamage = true;
		SkillBasePlus.Target_BaseDMG = (int)(BChar.GetStat.reg * 0.5f);
	}
}
