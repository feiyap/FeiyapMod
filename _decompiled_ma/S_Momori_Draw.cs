using System.Collections.Generic;
using GameDataEditor;

public class S_Momori_Draw : Skill_Momori
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		bool flag = false;
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.Info.KeyData == GDEItemKeys.Character_Momori)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			BattleSystem.instance.AllyTeam.Draw(2);
			return;
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(new List<Skill>
		{
			Skill.TempSkill(GDEItemKeys.Skill_S_Momori_Draw_0, BChar, BChar.MyTeam),
			Skill.TempSkill(GDEItemKeys.Skill_S_Momori_Draw_1, BChar, BChar.MyTeam)
		}, Del, "", back: false, ManaView: false));
	}

	private void Del(SkillButton Mybutton)
	{
		BattleChar battleChar = null;
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.Info.KeyData == GDEItemKeys.Character_Momori)
			{
				battleChar = aliveChar;
				break;
			}
		}
		if (battleChar == null)
		{
			return;
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Momori_Draw_0)
		{
			List<S_Momori_P> momoriPskill = GetMomoriPskill();
			int num = 0;
			if (num < momoriPskill.Count)
			{
				momoriPskill[num].SaveDMG -= 15;
				if (momoriPskill[num].SaveDMG <= 0)
				{
					momoriPskill[num].SaveDMG = 0;
				}
			}
			BattleSystem.instance.AllyTeam.Draw(2);
		}
		else if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Momori_Draw_1)
		{
			BattleSystem.DelayInput(P_Momori.MomoriPAdd(battleChar, 12));
			BattleSystem.instance.AllyTeam.Draw(3);
		}
	}
}
