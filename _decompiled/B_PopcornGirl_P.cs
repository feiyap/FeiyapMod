using System.Collections.Generic;

public class B_PopcornGirl_P : Buff, IP_SkillUse_User, IP_DamageTake
{
	public AI_PopcornGirl main;

	public EventBattle_PopcornGirl MainEvent;

	private bool flag;

	public override void Init()
	{
		base.Init();
		PlusStat.HideHP = true;
		main = (BChar as BattleEnemy).Ai as AI_PopcornGirl;
		PlusStat.Vanish = true;
		PassiveBase passiveBase = BattleSystem.instance.BattleExtended.Find((PassiveBase i) => i is EventBattle_PopcornGirl);
		if (passiveBase == null)
		{
			passiveBase = new EventBattle_PopcornGirl();
			BattleSystem.instance.BattleExtended.Add(passiveBase);
		}
		MainEvent = passiveBase as EventBattle_PopcornGirl;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance.TurnNum >= 1 && BattleSystem.instance.EnemyTeam.AliveChars.Count == 0 && !flag)
		{
			flag = true;
			PlusStat.Vanish = false;
		}
		if (!BattleSystem.instance.DelayWait && BattleSystem.instance.ActWindow.On && flag)
		{
			BattleSystem.DelayInputAfter(main.Del());
		}
	}

	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		string text = MainEvent.BattleTextList[0];
		if (SkillD.MySkill.KeyID == "S_PopcornGirl_1")
		{
			text = MainEvent.BattleTextList[1];
			PlayData.TSavedata.PopcornRewardInt = 1;
		}
		if (SkillD.MySkill.KeyID == "S_PopcornGirl_2")
		{
			text = MainEvent.BattleTextList[2];
			PlayData.TSavedata.PopcornRewardInt = 2;
		}
		if (SkillD.MySkill.KeyID == "S_PopcornGirl_3")
		{
			text = MainEvent.BattleTextList[3];
			PlayData.TSavedata.PopcornRewardInt = 3;
		}
		BattleSystem.instance.StartCoroutine(BattleText.InstBattleText_Co((BChar as BattleEnemy).MyUIObject.custom.Head.transform.position, text));
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		BChar.Info.Hp = BChar.GetStat.maxhp - 5;
	}
}
