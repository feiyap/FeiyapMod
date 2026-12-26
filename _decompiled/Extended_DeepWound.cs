public class Extended_DeepWound : Skill_Extended, IP_TurnEnd
{
	private int damage = 1;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override void SkillUseHand(BattleChar Target)
	{
		BChar.Damage(BChar, damage, Cri: false, Pain: true);
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", damage.ToString());
	}

	public void TurnEnd()
	{
		SelfDestroy();
	}
}
