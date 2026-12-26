using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_TheDealer_2_2 : Skill_Extended, IP_ParticleOut_After
{
	private BattleChar Target = new BattleChar();

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
	}

	public void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == "S_TheDealer_2_0")
		{
			Skill skill = Skill.TempSkill("S_TheDealer_2_3", BChar, BChar.MyTeam);
			if (!Target.NullCheck())
			{
				BChar.ParticleOut(skill, Target);
			}
		}
		if (Mybutton.Myskill.MySkill.KeyID == "S_TheDealer_2_1")
		{
			Skill skill2 = Skill.TempSkill("S_TheDealer_2_3", BChar, BChar.MyTeam);
			List<BattleChar> list = new List<BattleChar>();
			list.AddRange(BattleSystem.instance.AllyList);
			list.Remove(Target);
			BattleChar battleChar = list.Random(BChar.GetRandomClass().Main);
			if (!battleChar.NullCheck())
			{
				BChar.ParticleOut(skill2, battleChar);
			}
		}
	}

	private IEnumerator AfterAttack(BattleChar target)
	{
		yield return new WaitForSecondsRealtime(0.2f);
		if (!target.NullCheck() && target.HP < 1)
		{
			BattleSystem.instance.AllyTeam.AP++;
		}
	}

	public IEnumerator ParticleOut_After(Skill SkillD, List<BattleChar> Targets)
	{
		if (Targets.Count > 0 && !Targets[0].NullCheck() && Targets[0].Info.Ally)
		{
			Target = Targets[0];
		}
		yield return new WaitForFixedUpdate();
		BattleSystem.DelayInputAfter(AfterAttack(Target));
		yield return new WaitForSeconds(0.3f);
		if (BattleSystem.instance.AllyList.Count <= 0)
		{
			yield break;
		}
		if (BattleSystem.instance.AllyList.Count == 1)
		{
			Skill skill = Skill.TempSkill("S_TheDealer_2_3", BChar, BChar.MyTeam);
			if (!Target.NullCheck())
			{
				yield return new WaitForSeconds(0.3f);
				BChar.ParticleOut(skill, Target);
			}
		}
		else
		{
			BattleSystem.DelayInputAfter(BattleSystem.I_OtherSkillSelect(new List<Skill>
			{
				Skill.TempSkill("S_TheDealer_2_0", MySkill.Master, MySkill.Master.MyTeam),
				Skill.TempSkill("S_TheDealer_2_1", MySkill.Master, MySkill.Master.MyTeam)
			}, Del, "Select effect", back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
		}
	}
}
