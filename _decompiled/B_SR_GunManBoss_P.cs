using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_SR_GunManBoss_P : Buff, IP_Draw, IP_BattleStart_Ones, IP_BattleStart_UIOnBefore, IP_Dead
{
	private Animator MainAni;

	public void BattleStartUIOnBefore(BattleSystem Ins)
	{
		if (SaveManager.NowData.storydata.Gunman == 0)
		{
			((BChar as BattleEnemy).MyComponent as C_Gunman).Dialogues[0].Activate();
		}
		else if (SaveManager.NowData.storydata.Gunman == 1)
		{
			((BChar as BattleEnemy).MyComponent as C_Gunman).Dialogues[2].Activate();
			SaveManager.NowData.storydata.Gunman++;
		}
		else if (SaveManager.NowData.storydata.Gunman == 2)
		{
			((BChar as BattleEnemy).MyComponent as C_Gunman).Dialogues[3].Activate();
			SaveManager.NowData.storydata.Gunman++;
		}
		else
		{
			BattleSystem.DelayInput(Start1());
		}
	}

	public IEnumerator Start1()
	{
		switch (Random.Range(0, 5))
		{
		case 0:
			yield return BattleText.InstBattleText_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_Gunman_0).Name, targetlook: true);
			break;
		case 1:
			yield return BattleText.InstBattleText_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_Gunman_1).Name, targetlook: true);
			break;
		case 2:
			yield return BattleText.InstBattleText_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_Gunman_2).Name, targetlook: true);
			break;
		case 3:
			yield return BattleText.InstBattleText_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_Gunman_3).Name, targetlook: true);
			break;
		case 4:
			yield return BattleText.InstBattleText_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_Gunman_4).Name, targetlook: true);
			break;
		}
	}

	public IEnumerator StartSilver(BattleAlly silver)
	{
		yield return BattleText.InstBattleTextAlly_Co(silver, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_Gunman_Silver_0).Name, Event: true);
		yield return new WaitForSecondsRealtime(1f);
		yield return BattleText.InstBattleTextAlly_Co(silver, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_Gunman_Silver_1).Name, Event: true);
		yield return new WaitForSecondsRealtime(1f);
	}

	public void Dead()
	{
		BattleSystem.DelayInputAfter(DEAD());
	}

	public IEnumerator DEAD()
	{
		BattleAlly Press = BChar.BattleInfo.AllyList.Find((BattleAlly a) => a.Info.KeyData == GDEItemKeys.Character_SilverStein);
		if (Press != null)
		{
			yield return BattleText.InstBattleTextAlly_Co(Press, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_Gunman_Silver_2).Name, Event: true);
			yield return new WaitForSecondsRealtime(1f);
			yield return BattleText.InstBattleTextAlly_Co(Press, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_Gunman_Silver_3).Name, Event: true);
			yield return new WaitForSecondsRealtime(1f);
		}
	}

	public override void Init()
	{
		base.Init();
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)(BChar.GetStat.atk * 0.65f)).ToString()).Replace("&b", ((int)((float)(int)(BChar.GetStat.atk * 0.65f) * 0.66f)).ToString());
	}

	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (!NotDraw)
		{
			if (BChar.BuffFind(GDEItemKeys.Buff_B_SR_GunManBoss_P3))
			{
				bool flag = false;
				if (SaveManager.Difficalty == 0)
				{
					if (BChar.BuffReturn(GDEItemKeys.Buff_B_SR_GunManBoss_P3).StackNum >= 7)
					{
						flag = true;
					}
				}
				else if (BChar.BuffReturn(GDEItemKeys.Buff_B_SR_GunManBoss_P3).StackNum >= 5)
				{
					flag = true;
				}
				if (flag)
				{
					BChar.BuffRemove(GDEItemKeys.Buff_B_SR_GunManBoss_P3);
					foreach (Skill skill2 in BattleSystem.instance.AllyTeam.Skills)
					{
						if (skill2.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Gunmanboss_Ex) != null)
						{
							Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Gunman_P, BChar, BChar.MyTeam);
							skill2.Master.BuffFind(GDEItemKeys.Buff_B_GummanBoss_0_T);
							if (skill2.Master.BuffFind(GDEItemKeys.Buff_B_SR_GunmanBoss_P_1))
							{
								Skill_Extended skill_Extended = new Skill_Extended();
								skill_Extended.PlusPerStat.Damage = 66 * skill2.Master.BuffReturn(GDEItemKeys.Buff_B_SR_GunmanBoss_P_1).StackNum;
								skill.ExtendedAdd(skill_Extended);
							}
							Skill_Extended skill_Extended2 = new Skill_Extended();
							skill_Extended2.PlusSkillStat.Penetration = 100f;
							skill.ExtendedAdd(skill_Extended2);
							BChar.ParticleOut(skill, skill2.Master);
							if (BE != null)
							{
								Object.Instantiate(BE.GetComponent<GunmanCylinder>().Particle3, BE.GetComponent<GunmanCylinder>().Holder.transform);
							}
							break;
						}
					}
				}
				else
				{
					BChar.BuffAdd(GDEItemKeys.Buff_B_SR_GunManBoss_P3, BChar);
				}
			}
			else
			{
				BChar.BuffAdd(GDEItemKeys.Buff_B_SR_GunManBoss_P3, BChar);
			}
		}
		if (BE != null && MainAni == null)
		{
			MainAni = BE.GetComponent<Animator>();
		}
		if (BE != null && MainAni != null)
		{
			if (BChar.BuffFind(GDEItemKeys.Buff_B_SR_GunManBoss_P3))
			{
				if (SaveManager.Difficalty == 0)
				{
					MainAni.SetInteger("Stack", BChar.BuffReturn(GDEItemKeys.Buff_B_SR_GunManBoss_P3).StackNum - 2);
				}
				else
				{
					MainAni.SetInteger("Stack", BChar.BuffReturn(GDEItemKeys.Buff_B_SR_GunManBoss_P3).StackNum);
				}
			}
			else
			{
				MainAni.SetInteger("Stack", 0);
			}
		}
		yield return new WaitForSeconds(0.3f);
		yield return null;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count && BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind_DataName(GDEItemKeys.SkillExtended_Gunmanboss_Ex) == null; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind_DataName(GDEItemKeys.SkillExtended_Gunmanboss_Ex) == null && !BattleSystem.instance.AllyTeam.Skills[i].Master.IsLucyNoC && !BattleSystem.instance.AllyTeam.Skills[i].Master.Dummy)
			{
				(BattleSystem.instance.AllyTeam.Skills[i].ExtendedAdd(GDEItemKeys.SkillExtended_Gunmanboss_Ex) as Gunmanboss_Ex).Bos = BChar;
				break;
			}
		}
	}

	public void BattleStart(BattleSystem Ins)
	{
		BattleAlly battleAlly = BChar.BattleInfo.AllyList.Find((BattleAlly a) => a.Info.KeyData == GDEItemKeys.Character_SilverStein);
		if (battleAlly != null)
		{
			BattleSystem.DelayInput(StartSilver(battleAlly));
		}
		Object.Instantiate((BChar as BattleEnemy).MyUIObject.custom.miscObject[2], BattleSystem.instance.MainUICanvas.transform);
	}
}
