using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class P_ProgramMaster_2nd : Buff, IP_HPChange, IP_EnemyAttackScene, IP_BattleStart_Ones, IP_SkillUse_User_After
{
	public AI_ProgramMaster2 main;

	private bool flag;

	private bool flag2;

	private bool flag3;

	private bool Double;

	public override void BuffOneAwake()
	{
		base.BuffOneAwake();
		if (PlayData.TSavedata.bMist == null || PlayData.TSavedata.bMist.Level3_Option != 0)
		{
			BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd(GDEItemKeys.Buff_B_ProgramMaster_LucyMain, BChar);
		}
	}

	public override void Init()
	{
		base.Init();
		main = (BChar as BattleEnemy).Ai as AI_ProgramMaster2;
		MasterAudio.StopAllOfSound("WhiteSpaceAmbi");
		MasterAudio.PlaySound("ProgramMaster_Boss_Theme_Phase2_(Intro)");
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (Char.HP <= 0)
		{
			Char.HP = 1;
			BattleSystem.DelayInputAfter(Heal());
		}
	}

	public IEnumerator Heal()
	{
		if (BChar.HP <= 1 && !flag3)
		{
			flag3 = true;
			if (!flag)
			{
				yield return new WaitForSeconds(1f);
				yield return BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_Enemy_ProgramMaster2nd.Desc_1);
			}
			if (flag)
			{
				yield return new WaitForSeconds(1f);
				yield return BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_Enemy_ProgramMaster2nd.Desc_2);
			}
			BChar.Heal(BChar, 999999f, Cri: false);
			if (!flag)
			{
				yield return new WaitForSeconds(1f);
				yield return BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_Enemy_ProgramMaster2nd.Desc_3);
				flag = true;
				PlusStat.maxhp = 9999 - BChar.GetStat.maxhp;
			}
			BChar.Heal(BChar, 999999f, Cri: false);
			yield return new WaitForFixedUpdate();
			flag3 = false;
		}
	}

	public IEnumerator EnemyAttackScene(Skill UseSkill, List<BattleChar> Targets)
	{
		if (UseSkill.MySkill.KeyID == GDEItemKeys.Skill_S_ProgramMaster2_Main)
		{
			Double = false;
			if (!flag2)
			{
				flag2 = true;
				yield return new WaitForSecondsRealtime(1f);
				yield return BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_Enemy_ProgramMaster2nd.Extinction, targetlook: true, -1);
				yield return new WaitForSecondsRealtime(1f);
			}
			List<Skill> list = new List<Skill>();
			BattleChar bc = new BattleChar();
			if (BattleSystem.instance.AllyTeam.AliveChars_Vanish.Count == 4)
			{
				bc = BattleSystem.instance.AllyTeam.AliveChars_Vanish[3];
			}
			if (BattleSystem.instance.AllyTeam.AliveChars_Vanish.Count == 3)
			{
				bc = BattleSystem.instance.AllyTeam.AliveChars_Vanish[2];
			}
			if (BattleSystem.instance.AllyTeam.AliveChars_Vanish.Count == 2)
			{
				Double = true;
				bc = BattleSystem.instance.AllyTeam.AliveChars_Vanish[1];
			}
			if (BattleSystem.instance.AllyTeam.AliveChars_Vanish.Count == 1)
			{
				bc = BattleSystem.instance.AllyTeam.AliveChars_Vanish[0];
			}
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_ProgramMaster2_LucyGuard, bc));
			yield return BattleSystem.I_OtherSkillSelect(list, Select, "....", back: false, ManaView: false, HideButtonView: false);
			Targets.Clear();
			Targets.Add(bc);
		}
		yield return null;
	}

	public void Select(SkillButton Mybutton)
	{
	}

	public IEnumerator Start()
	{
		foreach (BattleChar item in BattleSystem.instance.AllyTeam.AliveChars_Vanish)
		{
			item.BuffAdd("B_ProgramMaster2_NotDead", item);
		}
		MasterAudio.StopAllOfSound("ProgramMaster_Boss_Theme_Phase1_(Loop)");
		MasterAudio.StopAllOfSound("ProgramMaster_Boss_Theme_Phase1_(Intro)");
		GameObject gameObject = AddressableLoadManager.Instantiate("Assets/GDEDatas/Particle/ProgramMaster/ProgramMaster_Phase2Change.prefab", AddressableLoadManager.ManageType.Battle);
		gameObject.transform.position = BChar.GetTopPos();
		gameObject.GetComponent<SkillParticle>().init(null, BChar, BChar);
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, 0.1f, gameObject.transform.position.z);
		(BChar as BattleEnemy).MyUIObject.custom.miscObject[0].SetActive(value: true);
		yield return new WaitForSecondsRealtime(9f);
	}

	public void BattleStart(BattleSystem Ins)
	{
		BattleSystem.DelayInput(Start());
	}

	public void SkillUseAfter(Skill SkillD)
	{
		if (Double)
		{
			BattleSystem.DelayInputAfter(main.Del());
		}
	}
}
