using System.Collections;
using UnityEngine;

public class S_Ilya_5 : SkillExtedned_IlyaP
{
	public override void IlyaWaste()
	{
		base.IlyaWaste();
		BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(BChar, MySkill, Debuff: false, Quick: true, UseButton: false));
		BattleSystem.DelayInputAfter(Del());
	}

	public IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		if (!MySkill.isExcept && !MySkill.Disposable)
		{
			yield break;
		}
		Skill skill = BattleSystem.instance.AllyTeam.Skills_UsedDeck.Find((Skill a) => a.CharinfoSkilldata == MySkill.CharinfoSkilldata);
		if (skill == null)
		{
			skill = BattleSystem.instance.AllyTeam.Skills_Deck.Find((Skill a) => a.CharinfoSkilldata == MySkill.CharinfoSkilldata);
			if (skill != null)
			{
				BattleSystem.instance.AllyTeam.Skills_UsedDeck.Remove(skill);
				yield break;
			}
			skill = BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a.CharinfoSkilldata == MySkill.CharinfoSkilldata);
			if (skill != null)
			{
				BattleSystem.instance.AllyTeam.Skills.Remove(skill);
			}
		}
		else
		{
			BattleSystem.instance.AllyTeam.Skills_UsedDeck.Remove(skill);
		}
	}
}
