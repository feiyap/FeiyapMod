using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class S_BlackJack_Raise : Skill_Extended
{
	private bool _flag;

	public string UsedHitNum
	{
		get
		{
			if (B_CasinoGame.instance != null)
			{
				return B_CasinoGame.instance.UsedHitNum.ToString();
			}
			return "0";
		}
	}

	public override void DiscardSingle(bool Click)
	{
		base.DiscardSingle(Click);
		if (B_CasinoGame.instance != null && B_CasinoGame.instance.UsedHitNum < 2 && B_CasinoGame.instance.PlayerTurn)
		{
			BattleSystem.DelayInput(Del());
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (B_CasinoGame.instance != null && B_CasinoGame.instance.UsedHitNum < 2 && PlayData.TSavedata._Gold >= 500)
		{
			MasterAudio.PlaySound("CasinoNarhan_Raise");
			PlayData.TSavedata._Gold -= 500;
			B_CasinoGame.instance.Wager += 500;
			BattleSystem.DelayInput(Del());
		}
	}

	private IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		if (B_CasinoGame.instance != null && B_CasinoGame.instance.UsedHitNum < 2 && B_CasinoGame.instance.PlayerTurn && PlayData.TSavedata._Gold >= 500 && B_CasinoGame.instance.Wager < 1500)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_BlackJack_Raise, B_CasinoGame.FindFunctionCardMaster(BChar), BattleSystem.instance.AllyTeam);
			skill.isExcept = true;
			BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		}
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", UsedHitNum).ToString();
	}

	public override bool Terms()
	{
		if (B_CasinoGame.instance == null || B_CasinoGame.instance.UsedHitNum >= 2 || PlayData.TSavedata._Gold < 500 || B_CasinoGame.instance.Wager >= 1500)
		{
			return false;
		}
		return true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!_flag && (B_CasinoGame.instance == null || !B_CasinoGame.instance.PlayerTurn || B_CasinoGame.instance.UsedHitNum >= 2 || PlayData.TSavedata._Gold < 500 || B_CasinoGame.instance.Wager >= 1500))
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
