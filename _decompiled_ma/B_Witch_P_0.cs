using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class B_Witch_P_0 : Buff, IP_PlayerTurn, IP_Hit
{
	public List<string> CurseStrings = new List<string>();

	public bool SizzFlag;

	public override void Init()
	{
		base.Init();
		CurseStrings.Add(ScriptLocalization.CharText_Enemy_Witch.Talk_0);
		CurseStrings.Add(ScriptLocalization.CharText_Enemy_Witch.Talk_1);
		CurseStrings.Add(ScriptLocalization.CharText_Enemy_Witch.Talk_2);
		CurseStrings.Add(ScriptLocalization.CharText_Enemy_Witch.Talk_3);
		CurseStrings.Add(ScriptLocalization.CharText_Enemy_Witch.Talk_4);
		CurseStrings.Add(ScriptLocalization.CharText_Enemy_Witch.Talk_5);
	}

	public void Turn()
	{
		BattleSystem.DelayInput(TextOut());
	}

	public IEnumerator TextOut()
	{
		if (BattleSystem.instance.TurnNum == 1)
		{
			yield return BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, ScriptLocalization.CharText_Enemy_Witch.First_0);
			yield return new WaitForSecondsRealtime(1f);
		}
		if (BattleSystem.instance.TurnNum % 3 == 0)
		{
			yield return BattleSystem.instance.AllyTeam._Add(Skill.TempSkill(GDEItemKeys.Skill_S_Witch_2, BattleSystem.instance.AllyTeam.LucyAlly, BattleSystem.instance.AllyTeam), NotDraw: false);
		}
		else
		{
			yield return BattleSystem.instance.AllyTeam._Add(Skill.TempSkill(GDEItemKeys.Skill_S_Witch_P_0, BattleSystem.instance.AllyTeam.LucyAlly, BattleSystem.instance.AllyTeam), NotDraw: false);
		}
		if (BattleSystem.instance.TurnNum == 1)
		{
			yield return BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, ScriptLocalization.CharText_Enemy_Witch.First_1);
		}
		if (BattleSystem.instance.TurnNum >= 4 && Misc.RandomPer(100, 50) && CurseStrings.Count != 0)
		{
			string Temp = CurseStrings.Random();
			yield return BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, Temp);
			CurseStrings.Remove(Temp);
		}
		yield return null;
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (SP.SkillKey == GDEItemKeys.Skill_S_Sizz_P && !SizzFlag)
		{
			SizzFlag = true;
			BattleSystem.DelayInput(BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_Enemy_Witch.EveSp));
		}
	}
}
