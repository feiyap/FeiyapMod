public class S_Queen_11 : Skill_Extended
{
	public override bool TargetSelectExcept(BattleChar ExceptTarget)
	{
		if (ExceptTarget.GetBuffs(BattleChar.GETBUFFTYPE.DEBUFF, IsDisable: false).Count == 0)
		{
			return true;
		}
		return false;
	}
}
