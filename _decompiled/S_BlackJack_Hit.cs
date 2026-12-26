using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using UnityEngine;

public class S_BlackJack_Hit : Skill_Extended
{
	private bool _flag;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", B_CasinoGame.instance.UsedHitNum.ToString());
	}

	public override void Init()
	{
		base.Init();
		APChange = -99;
	}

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
			BattleSystem.DelayInput(Del1());
		}
	}

	private IEnumerator Del1()
	{
		yield return new WaitForFixedUpdate();
		if (B_CasinoGame.instance != null && B_CasinoGame.instance.PlayerTurn && !BattleSystem.instance.AllyTeam.Skills.Any((Skill i) => i.MySkill.KeyID == GDEItemKeys.Skill_S_BlackJack_Hit))
		{
			yield return Del();
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw();
		if (B_CasinoGame.instance.UsedHitNum < 4)
		{
			BattleSystem.instance.AllyTeam.AP++;
		}
		BattleSystem.instance.AllyTeam.LucyChar.Overload = 0;
		if (B_CasinoGame.instance != null)
		{
			B_CasinoGame.instance.UsedHitNum++;
		}
		BattleSystem.DelayInput(Del());
	}

	private IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		if (B_CasinoGame.instance != null && B_CasinoGame.instance.PlayerTurn)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_BlackJack_Hit, B_CasinoGame.FindFunctionCardMaster(BChar), BattleSystem.instance.AllyTeam);
			skill.isExcept = true;
			BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!_flag && (B_CasinoGame.instance == null || !B_CasinoGame.instance.PlayerTurn))
		{
			_flag = true;
			BattleSystem.DelayInputAfter(Del2());
		}
	}

	private IEnumerator Del2()
	{
		yield return new WaitForFixedUpdate();
		MySkill.Delete();
	}
}
