using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class P_ProgramMaster : Buff, IP_PlayerTurn, IP_HPChange, IP_Dead, IP_EnemyAttackScene
{
	public int Phase = 1;

	public bool First;

	public int Phase2SummonNum;

	private bool secondAttack;

	private BattleChar SelectTarget;

	public override void BuffOneAwake()
	{
		base.BuffOneAwake();
		if (PlayData.TSavedata.bMist == null || PlayData.TSavedata.bMist.Level3_Option != 0)
		{
			BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd(GDEItemKeys.Buff_B_ProgramMaster_LucyMain, BChar);
		}
		BattleSystem.instance.BattleExtended.Add(new BattleExtend_ProgramMaster());
	}

	public void Dead()
	{
		new List<BattleChar>().AddRange(BattleSystem.instance.EnemyTeam.AliveChars);
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			if (aliveChar != BChar)
			{
				aliveChar.Dead(notdeadeffect: true);
			}
		}
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (Phase == 1 && Misc.NumToPer(Char.GetStat.maxhp, Char.HP) <= 50f)
		{
			Phase = 2;
			if (PlayData.TSavedata.NowPlayMode == EPlayMode.FreeMode)
			{
				BattleSystem.DelayInput(Phase2Start());
				return;
			}
			First = true;
			secondAttack = true;
		}
	}

	public IEnumerator Phase2Start()
	{
		MasterAudio.StopAllOfSound("ProgramMaster_Boss_Theme_Phase1_(Intro)");
		MasterAudio.FadeOutAllOfSound("ProgramMaster_Boss_Theme_Phase1_(Loop)", 10f);
		BattleSystem.DelayInput(BattleSystem.instance.ForceAction(Skill.TempSkill(GDEItemKeys.Skill_S_ProgramMaster2_Main, BChar), BattleSystem.instance.AllyTeam.AliveChars[0], UseButton: false, Debuff: false, Quick: false));
		yield break;
	}

	public void Turn()
	{
		if (Phase == 2 && !First)
		{
			BattleSystem.DelayInput(BattleSystem.instance.NewEnemyAutoPos(GDEItemKeys.Enemy_ProgramMaster_0));
			First = true;
			Phase2SummonNum = 0;
		}
		else if (Phase2SummonNum >= 2)
		{
			BattleSystem.DelayInput(BattleSystem.instance.NewEnemyAutoPos(GDEItemKeys.Enemy_ProgramMaster_0));
		}
		else if (Phase == 2)
		{
			Phase2SummonNum++;
		}
	}

	public IEnumerator EnemyAttackScene(Skill UseSkill, List<BattleChar> Targets)
	{
		if (UseSkill.MySkill.KeyID == GDEItemKeys.Skill_S_ProgramMaster2_Main)
		{
			if (BattleSystem.instance.BattleWaitList.Count >= 1)
			{
				yield return new WaitForSecondsRealtime(0.2f);
			}
			yield return new WaitForSecondsRealtime(1f);
			yield return BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_Enemy_ProgramMaster2nd.Extinction, targetlook: true, -1);
			yield return new WaitForSecondsRealtime(0.5f);
			List<Skill> list = new List<Skill>();
			foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
			{
				list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_ProgramMaster2_LucyGuard, aliveChar));
			}
			yield return BattleSystem.I_OtherSkillSelect(list, Select, "....", back: false, ManaView: false, HideButtonView: false);
			if (SelectTarget != null)
			{
				Targets.Clear();
				Targets.Add(SelectTarget);
			}
			else
			{
				Targets.Add(BattleSystem.instance.AllyTeam.AliveChars[0]);
			}
		}
		yield return null;
	}

	public void Select(SkillButton Mybutton)
	{
		SelectTarget = Mybutton.Myskill.Master;
		MasterAudio.PlaySound("ProgramMaster_Boss_Theme_Phase2_(Intro)");
	}
}
