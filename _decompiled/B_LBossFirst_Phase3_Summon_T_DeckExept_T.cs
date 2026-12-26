using System.Collections;
using System.Collections.Generic;
using I2.Loc;

public class B_LBossFirst_Phase3_Summon_T_DeckExept_T : Buff, IP_PlayerTurn
{
	public void Del(SkillButton Mybutton)
	{
		BattleSystem.instance.AllyTeam.Draw(Mybutton.Myskill, DrawInput);
	}

	public void DrawInput(Skill skill)
	{
		skill.Except();
	}

	public IEnumerator Turns()
	{
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < 1; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills_Deck.Count == 0)
			{
				break;
			}
			Skill item = BattleSystem.instance.AllyTeam.Skills_Deck[0];
			list.Add(item);
		}
		if (list.Count != 0)
		{
			BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.King_1));
		}
		yield return null;
	}

	public void Turn()
	{
		BattleSystem.DelayInputAfter(Turns());
	}
}
