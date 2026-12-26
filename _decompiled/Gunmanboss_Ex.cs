public class Gunmanboss_Ex : Skill_Extended
{
	public BattleChar Bos;

	public bool flag;

	public override void Init()
	{
		base.Init();
		NoClone = true;
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(Bos.GetStat.atk * 0.65f)).ToString()).Replace("&b", ((int)((float)(int)(BChar.GetStat.atk * 0.65f) * 0.66f)).ToString());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}
}
