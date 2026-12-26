using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class S_TW_Blue_9 : Skill_Extended
{
	private BattleChar SaveTarget;

	public int plusDamage => (int)(BChar.GetStat.reg * 0.6f);

	public int plusHeal => (int)(BChar.GetStat.reg * 0.6f);

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", plusDamage.ToString()).Replace("&b", plusHeal.ToString());
	}

	public override void FixedUpdate()
	{
		SkillBasePlus.Target_BaseDMG = plusDamage;
		base.FixedUpdate();
	}

	public override void Init()
	{
		SkillBasePlus.Target_BaseDMG = plusDamage;
		OnePassive = true;
		base.Init();
	}

	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		if (MySkill.ExtendedFind<Ex_TW_Blue_9>() == null)
		{
			base.SkillUseSingleAfter(SkillD, Targets);
			SaveTarget = Targets[0];
			List<Skill> list = new List<Skill>();
			list.AddRange(BattleSystem.instance.AllyTeam.Skills_UsedDeck);
			BattleSystem.DelayInput(Delay(list));
		}
	}

	private void Del(SkillButton Myskill)
	{
	}

	public IEnumerator Delay(List<Skill> skills)
	{
		yield return new WaitForFixedUpdate();
		List<Skill> skills2 = new List<Skill>();
		int AP = 0;
		for (int i = 0; i < 1 && skills.Count > i; i++)
		{
			if (skills[i].CharinfoSkilldata == MySkill.CharinfoSkilldata)
			{
				i++;
			}
			if (skills.Count <= i)
			{
				break;
			}
			if (skills[i] != null)
			{
				foreach (Skill_Extended allExtended in skills[i].AllExtendeds)
				{
					allExtended.FixedUpdate();
				}
			}
			int aP = skills[i].AP;
			if (AP <= aP)
			{
				AP = aP;
			}
			skills2.Add(skills[i]);
		}
		if (skills2.Count == 0)
		{
			yield return null;
		}
		if (AP >= 3)
		{
			AP = 3;
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skills2, Del, ScriptLocalization.System_SkillSelect.EffectSelect));
		BattleSystem.DelayInput(Delay2(AP));
	}

	public IEnumerator Delay2(int Num)
	{
		if (CharacterSkinData.SkinCheck(GDEItemKeys.Character_TW_Blue, checkOriginSkin: true) && MySkill.Master.Info.KeyData == GDEItemKeys.Character_TW_Blue && Num >= 1)
		{
			AddressableLoadManager.Instantiate(MySkill.MySkill.SubParticle_Path[0], AddressableLoadManager.ManageType.Character).transform.position = new Vector3(0f, 4f, 13f);
		}
		for (int i = 0; i < Num; i++)
		{
			BattleSystem.DelayDialogueInput(Ienum(Num));
		}
		yield return null;
	}

	public IEnumerator Ienum(int Num)
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_TW_Blue_9, BChar, BChar.MyTeam);
		Skill_Extended extended = new Skill_Extended();
		skill.ExtendedAdd(extended);
		skill.isExcept = true;
		skill.FreeUse = true;
		skill.PlusHit = true;
		skill.ExtendedAdd(new Ex_TW_Blue_9());
		if (SaveTarget.IsDead)
		{
			BChar.ParticleOut(MySkill, skill, BChar.BattleInfo.EnemyList.Random(BChar.GetRandomClass().Main));
		}
		else
		{
			BChar.ParticleOut(MySkill, skill, SaveTarget);
		}
		int num = 10000;
		BattleChar battleChar = null;
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (num > aliveChar.HP && aliveChar.HP < aliveChar.GetStat.maxhp)
			{
				battleChar = aliveChar;
				num = aliveChar.HP;
			}
		}
		if (battleChar.NullCheck())
		{
			battleChar = BattleSystem.instance.AllyTeam.FindChar_LowHP();
		}
		battleChar.Heal(BChar, 60, 0, (int)BChar.GetStat.cri);
		yield return new WaitForFixedUpdate();
	}
}
