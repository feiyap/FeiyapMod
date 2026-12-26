using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class EventBattle_LucyStory_WitchBattle : PassiveBase, IP_BattleStart_UIOnBefore, IP_FirstDrawBefore, IP_PlayerTurn_EnemyAfter, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public void FirstDrawBefore(List<Skill> Skills_Deck)
	{
	}

	public void PlayerTurn_EnemyAfter()
	{
		if (BattleSystem.instance.TurnNum == 1)
		{
			BattleSystem.instance.EnemyTeam.AliveChars[0].BuffAdd(GDEItemKeys.Buff_B_LucyStory_Witch_HeinBuff, BattleSystem.instance.EnemyTeam.AliveChars[0]);
			BattleSystem.instance.CantTurnEnd = true;
			BattleSystem.DelayInput(PlayDialogue1());
		}
		if (BattleSystem.instance.TurnNum == 2)
		{
			BattleSystem.instance.CantTurnEnd = true;
			BattleSystem.DelayInput(PlayDialogue2());
		}
		if (BattleSystem.instance.TurnNum == 3)
		{
			BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd(GDEItemKeys.Buff_B_LucyStory_Witch_Afraid, BattleSystem.instance.AllyTeam.LucyAlly);
			BattleSystem.DelayInput(PlayDialogue4());
		}
		if (BattleSystem.instance.TurnNum == 4)
		{
			BattleSystem.DelayInput(PlayDialogue5());
		}
		if (BattleSystem.instance.TurnNum == 5)
		{
			BattleSystem.DelayInput(PlayDialogueWitchi3());
			BattleSystem.DelayInput(AttackAfterWitchi3());
			BattleSystem.DelayInput(PlayDialogueWitchi4());
			BattleSystem.DelayInput(AttackAfterWitchi4());
			BattleSystem.DelayInput(PlayDialogue6());
		}
	}

	public void BattleStartUIOnBefore(BattleSystem Ins)
	{
		Ins.CantTurnEnd = true;
		Ins.AllyTeam.AliveChars[0].HP = 20;
		Ins.AllyTeam.AliveChars[0].Recovery = 20;
		Ins.AllyTeam.AliveChars[1].HP = 11;
		Ins.AllyTeam.AliveChars[1].Recovery = 11;
		Ins.AllyTeam.AliveChars[2].HP = 18;
		Ins.AllyTeam.AliveChars[2].Recovery = 18;
		(Ins.AllyTeam.AliveChars[2] as BattleAlly).Info.OriginStat.DeadImmune = -100;
		(Ins.AllyTeam.AliveChars[1] as BattleAlly).Info.OriginStat.DeadImmune = -100;
		(Ins.AllyTeam.AliveChars[0] as BattleAlly).Info.OriginStat.DeadImmune = -100;
		Ins.AllyTeam.AliveChars[2].BuffAdd(GDEItemKeys.Buff_B_LucyStory_Witch_HeinBuff, Ins.AllyTeam.AliveChars[2]);
	}

	public IEnumerator PlayDialogue1()
	{
		yield return new WaitForSecondsRealtime(1f);
		(BattleSystem.instance.Battledialogue as BattleDialogue).Dialogues[0].Activate();
	}

	public IEnumerator PlayDialogue2()
	{
		yield return new WaitForSecondsRealtime(1f);
		(BattleSystem.instance.Battledialogue as BattleDialogue).Dialogues[2].Activate();
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum == 3)
		{
			BattleSystem.DelayInput(PlayDialogue3());
		}
	}

	public IEnumerator PlayDialogue3()
	{
		yield return new WaitForSecondsRealtime(1f);
		(BattleSystem.instance.Battledialogue as BattleDialogue).Dialogues[4].Activate();
	}

	public IEnumerator PlayDialogue4()
	{
		yield return new WaitForSecondsRealtime(1f);
		(BattleSystem.instance.Battledialogue as BattleDialogue).Dialogues[5].Activate();
	}

	public IEnumerator PlayDialogue5()
	{
		yield return new WaitForSecondsRealtime(1f);
		(BattleSystem.instance.Battledialogue as BattleDialogue).Dialogues[7].Activate();
	}

	public IEnumerator PlayDialogueWitchi3()
	{
		yield return new WaitForSecondsRealtime(1f);
		(BattleSystem.instance.Battledialogue as BattleDialogue).Dialogues[12].Activate();
	}

	public IEnumerator AttackAfterWitchi3()
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Hein_9, BattleSystem.instance.AllyTeam.AliveChars[1], BattleSystem.instance.AllyTeam);
		skill.ExtendedAdd(new Extended_100Hit());
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ForceAction(skill, BattleSystem.instance.EnemyTeam.AliveChars[0], UseButton: false, Debuff: false, Quick: true));
	}

	public IEnumerator AttackAfterWitchi4()
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Hein_11, BattleSystem.instance.AllyTeam.AliveChars[1], BattleSystem.instance.AllyTeam);
		Skill_Extended skill_Extended = new Skill_Extended();
		skill_Extended.SkillBasePlus.Target_BaseDMG = 15;
		skill.ExtendedAdd(new Extended_100Hit());
		skill.ExtendedAdd(skill_Extended);
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ForceAction(skill, BattleSystem.instance.EnemyTeam.AliveChars[0], UseButton: false, Debuff: false, Quick: true));
	}

	public IEnumerator PlayDialogueWitchi4()
	{
		yield return new WaitForSecondsRealtime(1f);
		(BattleSystem.instance.Battledialogue as BattleDialogue).Dialogues[13].Activate();
	}

	public IEnumerator PlayDialogue6()
	{
		yield return new WaitForSecondsRealtime(1f);
		(BattleSystem.instance.Battledialogue as BattleDialogue).Dialogues[9].Activate();
		(BattleSystem.instance.Battledialogue as BattleDialogue).Dialogues[9].DialogueEnd.AddListener(delegate
		{
			PlayData.IsSkip = false;
		});
	}
}
