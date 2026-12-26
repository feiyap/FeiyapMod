using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class B_Story_WitchBoss_P : Buff, IP_PlayerTurn, IP_HPChange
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
		yield return BattleSystem.instance.AllyTeam._Add(Skill.TempSkill(GDEItemKeys.Skill_S_Story_Witch_P_0, BattleSystem.instance.AllyTeam.LucyAlly, BattleSystem.instance.AllyTeam), NotDraw: false);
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

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (BChar.HP <= 0)
		{
			BChar.HP = 1;
		}
	}
}
