using System.Collections.Generic;

public class Extended_BodyGuard : Skill_Extended
{
	public BattleChar Target;

	public List<BattleChar> SaveTargets;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&name", Target.Info.Name).Replace("&myname", BChar.Info.Name);
	}
}
