public class SwordOfStar_Ex : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		SkillBasePlus.Target_BaseDMG = (int)Misc.PerToNum(BChar.GetStat.maxhp, 40f);
	}
}
