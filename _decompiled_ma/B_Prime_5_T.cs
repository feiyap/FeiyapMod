using System.Collections;

public class B_Prime_5_T : Buff, IP_SkillUse_User_After
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = -25;
		PlusStat.Weak = true;
	}

	public void SkillUseAfter(Skill SkillD)
	{
		BattleSystem.DelayInput(SkillUseAfter());
	}

	public IEnumerator SkillUseAfter()
	{
		SelfStackDestroy();
		yield return null;
	}
}
