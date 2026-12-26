using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Transcendence_Main : Skill_Extended
{
	private int ReturnPer()
	{
		int result = 5;
		if (PlayData.TSavedata.bMist != null)
		{
			if (PlayData.TSavedata.bMist.CurseCardNum == 1)
			{
				result = 5;
			}
			if (PlayData.TSavedata.bMist.CurseCardNum == 2)
			{
				result = 15;
			}
			if (PlayData.TSavedata.bMist.CurseCardNum == 3)
			{
				result = 25;
			}
			if (PlayData.TSavedata.bMist.CurseCardNum == 4)
			{
				result = 25;
			}
			if (PlayData.TSavedata.bMist.CurseCardNum == 5)
			{
				result = 25;
			}
			if (PlayData.TSavedata.bMist.CurseCardNum == 6)
			{
				result = 100;
			}
		}
		return result;
	}

	public override IEnumerator DrawAction()
	{
		List<string> list = new List<string>();
		int per = ReturnPer();
		if (RandomManager.RandomPer(BChar.GetRandomClass().Main, 100, per))
		{
			list.Add(GDEItemKeys.Skill_S_Transcendence_Virtue);
			if (PlayData.TSavedata.bMist != null)
			{
				PlayData.TSavedata.bMist.CurseCardNum = 0;
			}
		}
		else
		{
			list.Add(GDEItemKeys.Skill_S_Transcendence_ManaMinus);
			list.Add(GDEItemKeys.Skill_S_Transcendence_PainDamage);
			list.Add(GDEItemKeys.Skill_S_Transcendence_Resist);
			list.Add(GDEItemKeys.Skill_S_Transcendence_Shield);
			list.Add(GDEItemKeys.Skill_S_Transcendence_Stun);
			if (PlayData.TSavedata.bMist != null)
			{
				PlayData.TSavedata.bMist.CurseCardNum++;
			}
		}
		BattleSystem.DelayInputAfter(BattleSystem.I_OtherSkillSelect(new List<Skill> { Skill.TempSkill(list.Random(BChar.GetRandomClass().Main), BattleSystem.instance.AllyTeam.LucyAlly) }, SelectSkill, ScriptLocalization.System_SkillSelect.BloodMyst, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
		yield return null;
	}

	private void SelectSkill(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Transcendence_ManaMinus)
		{
			BattleSystem.instance.AllyTeam.AP--;
		}
		else if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Transcendence_PainDamage)
		{
			if (BattleSystem.instance.AllyTeam.AliveChars.Count >= 1)
			{
				BattleChar battleChar = BattleSystem.instance.AllyTeam.AliveChars[0];
				foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
				{
					if (battleChar.HP < aliveChar.HP)
					{
						battleChar = aliveChar;
					}
				}
				battleChar.Damage(BattleSystem.instance.DummyChar, 12, Cri: false, Pain: true, NOEFFECT: true);
			}
		}
		else if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Transcendence_Stun)
		{
			BattleSystem.instance.AllyTeam.AliveChars.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BattleSystem.instance.DummyChar, hide: false, 200);
		}
		else if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Transcendence_Shield)
		{
			foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
			{
				enemy.BuffAdd(GDEItemKeys.Buff_B_Armor_P_1, BattleSystem.instance.DummyChar);
			}
		}
		else if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Transcendence_Resist)
		{
			foreach (BattleEnemy enemy2 in BattleSystem.instance.EnemyList)
			{
				enemy2.BuffAdd(GDEItemKeys.Buff_B_Blockdebuff, BattleSystem.instance.DummyChar);
			}
		}
		else if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Transcendence_Virtue)
		{
			BattleSystem.instance.AllyTeam.Draw();
			BattleSystem.instance.AllyTeam.AP++;
		}
		if (MySkill != null && MySkill.MyButton != null)
		{
			MySkill.Except();
		}
	}
}
