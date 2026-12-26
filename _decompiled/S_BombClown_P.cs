using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class S_BombClown_P : Skill_Extended
{
	public int ApChange1;

	public int ApChange2 = -1;

	private float updatetime;

	public bool Switch;

	public P_BombClown_0 MainPassive;

	public bool AP2On;

	public bool BombFun;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((float)(int)BChar.GetStat.atk * 1.2f).ToString());
	}

	public override void EnemyCastEnqueueInit()
	{
		BombFun = false;
		ApChange1 = RandomManager.RandomInt(BChar.GetRandomClass().Main, 0, 4);
		if (MainPassive == null && BChar.BuffFind(GDEItemKeys.Buff_P_BombClown_0))
		{
			MainPassive = BChar.BuffReturn(GDEItemKeys.Buff_P_BombClown_0) as P_BombClown_0;
		}
		if (SaveManager.Difficalty == 2)
		{
			AP2On = true;
			if (AP2On)
			{
				do
				{
					ApChange2 = RandomManager.RandomInt(BChar.GetRandomClass().Main, 0, 4);
				}
				while (ApChange1 == ApChange2);
			}
		}
		APChange = ApChange1;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (MainPassive == null)
		{
			MainPassive = BChar.BuffReturn(GDEItemKeys.Buff_P_BombClown_0) as P_BombClown_0;
		}
		MainPassive.On = true;
		MainPassive.AP1 = ApChange1;
		MainPassive.AP2 = ApChange2;
		if (ApChange2 >= 0)
		{
			MainPassive.Ap2On = true;
		}
		if (!AP2On)
		{
			return;
		}
		updatetime += Time.deltaTime;
		if (updatetime >= 1f)
		{
			updatetime = 0f;
			Switch = !Switch;
			if (Switch)
			{
				APChange = ApChange2;
			}
			else
			{
				APChange = ApChange1;
			}
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.MySkill.KeyID != GDEItemKeys.Skill_S_BombClown_B_0)
			{
				if (skill.AP == ApChange1)
				{
					BattleSystem.DelayInput(Boom());
				}
				if (AP2On && skill.AP == ApChange2)
				{
					BattleSystem.DelayInput(Boom());
				}
			}
		}
	}

	public IEnumerator Boom()
	{
		if (!BombFun)
		{
			MasterAudio.PlaySound("BombClown_0");
			BombFun = true;
		}
		yield return new WaitForSecondsRealtime(0.5f);
		BChar.ParticleOut(MySkill, Skill.TempSkill(GDEItemKeys.Skill_S_BombClown_P_PlusHit, BChar, BChar.MyTeam), BattleSystem.instance.AllyTeam.AliveChars.Random());
		MainPassive.On = false;
	}
}
