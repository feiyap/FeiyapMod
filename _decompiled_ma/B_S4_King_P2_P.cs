using System.Collections;
using System.Collections.Generic;
using I2.Loc;

public class B_S4_King_P2_P : Buff, IP_TurnEnd
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (Misc.NullCheck(ally.Info.GetData.FixedBasicSkill))
			{
				ally.MyBasicSkill.buttonData.Disposable = true;
				ally.BasicSkill.Disposable = true;
			}
		}
	}

	public void TurnEnd()
	{
		BattleSystem.DelayInputAfter(Turns());
		BattleSystem.DelayInputAfter(Turns());
	}

	public IEnumerator Turns()
	{
		List<Skill> list = new List<Skill>();
		foreach (Skill item2 in BattleSystem.instance.AllyTeam.Skills_Deck)
		{
			list.Add(item2);
		}
		List<Skill> list2 = new List<Skill>();
		for (int i = 0; i < 2; i++)
		{
			if (list.Count == 0)
			{
				break;
			}
			Skill item = list.Random(BChar.GetRandomClass().Main);
			list2.Add(item);
			list.Remove(item);
		}
		if (list2.Count != 0)
		{
			BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list2, Del, ScriptLocalization.System_SkillSelect.King_1));
		}
		yield return null;
	}

	public void Del(SkillButton Mybutton)
	{
		BattleSystem.instance.AllyTeam.Draw(Mybutton.Myskill, DrawInput);
	}

	public void DrawInput(Skill skill)
	{
		skill.Except();
	}
}
