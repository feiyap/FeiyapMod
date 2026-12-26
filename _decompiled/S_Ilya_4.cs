public class S_Ilya_4 : Skill_Extended, IP_DamageChange
{
	public override void Init()
	{
		OnePassive = true;
		base.Init();
	}

	public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
	{
		if (Target.GetBuffs(BattleChar.GETBUFFTYPE.DOT, IsDisable: false).Count != 0)
		{
			Cri = true;
		}
		return Damage;
	}
}
