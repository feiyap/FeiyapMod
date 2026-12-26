public class S_ProgramMaster_1_Select : Skill_Extended
{
	public BattleChar MasterChar;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(MasterChar.GetStat.atk * 1.8f)).ToString());
	}
}
