using System.Collections;
using System.Collections.Generic;
using I2.Loc;

public class S_Ghost_0 : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		base.AttackEffectSingle(hit, SP, DMG, Heal);
		List<Skill> list = new List<Skill>();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.IsDamage)
			{
				list.Add(skill);
			}
		}
		if (list.Count >= 2)
		{
			BattleSystem.DelayInputAfter(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.King_1));
		}
	}

	public void Del(SkillButton skillbutton)
	{
		BattleSystem.DelayInput(Except(skillbutton));
	}

	public IEnumerator Except(SkillButton skillbutton)
	{
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i] == skillbutton.Myskill)
			{
				yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
				BattleSystem.instance.AllyTeam.Skills[i].Except();
			}
		}
		yield return null;
	}
}
