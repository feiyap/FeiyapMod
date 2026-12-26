using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_BlackJack_Stand : Skill_Extended
{
	private bool _flag;

	public override IEnumerator DrawAction()
	{
		if (B_CasinoGame.instance == null || !B_CasinoGame.instance.PlayerTurn)
		{
			MySkill.Delete();
		}
		yield break;
	}

	public override void DiscardSingle(bool Click)
	{
		base.DiscardSingle(Click);
		if (B_CasinoGame.instance != null && B_CasinoGame.instance.PlayerTurn)
		{
			BattleSystem.DelayInput(Del());
		}
	}

	private IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_BlackJack_Stand, B_CasinoGame.FindFunctionCardMaster(BChar), BattleSystem.instance.AllyTeam);
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (B_CasinoGame.instance != null && B_CasinoGame.instance.PlayerTurn)
		{
			B_CasinoGame.instance.BlackJack_EnemyTurn();
		}
	}

	public override void Init()
	{
		base.Init();
		SetAlwaysCanUse = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!_flag && (B_CasinoGame.instance == null || !B_CasinoGame.instance.PlayerTurn))
		{
			_flag = true;
			BattleSystem.DelayInputAfter(Del1());
		}
	}

	private IEnumerator Del1()
	{
		yield return new WaitForFixedUpdate();
		MySkill.Delete();
	}
}
