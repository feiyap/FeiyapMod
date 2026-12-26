using System.Collections;

public class S_LucyCurse_Banana : Skill_Extended, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override IEnumerator DrawAction()
	{
		BattleSystem.instance.AllyTeam.Draw();
		return base.DrawAction();
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (!skill.Master.IsLucyNoC)
		{
			BattleSystem.DelayInput(DelayDamage(skill));
		}
	}

	public IEnumerator DelayDamage(Skill skill)
	{
		skill.Master.Damage(skill.Master, 3, Cri: false, Pain: true, NOEFFECT: false, 100);
		yield return null;
	}
}
