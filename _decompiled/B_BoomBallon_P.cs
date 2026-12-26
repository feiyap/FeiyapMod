using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_BoomBallon_P : Buff, IP_HPChange, IP_SkillUse_User_After
{
	public int SelfNum;

	public string EnableKey;

	public string UseBuff;

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (Char.HP <= 0)
		{
			Enable();
		}
	}

	public void Enable()
	{
		BattleSystem.DelayInput(DelayEnable());
	}

	public IEnumerator DelayEnable()
	{
		yield return new WaitForSecondsRealtime(0.25f);
		BattleSystem.instance.DummyChar.ParticleOut(Skill.TempSkill(EnableKey, BattleSystem.instance.DummyChar, BattleSystem.instance.DummyChar.MyTeam), BattleSystem.instance.GetGlobalChar());
	}

	public override void FixedUpdate()
	{
		foreach (BattleEnemy enemy in BChar.BattleInfo.EnemyList)
		{
			if (enemy != BChar && !enemy.BuffFind(UseBuff))
			{
				enemy.BuffAdd(UseBuff, BChar);
			}
		}
	}

	public override void Init()
	{
		base.Init();
		isStackDestroy = true;
		SelfNum = RandomManager.RandomInt(BChar.GetRandomClass().Main, 2, 6);
		BallonInit();
	}

	public virtual void BallonInit()
	{
		EnableKey = GDEItemKeys.Skill_S_BoomBalloon_1;
		UseBuff = GDEItemKeys.Buff_B_BoomBalloon_P_0;
	}

	public void SkillUseAfter(Skill SkillD)
	{
		if (SkillD.MySkill.KeyID == GDEItemKeys.Skill_S_BoomBalloon_0)
		{
			SelfNum--;
			if (SelfNum <= 0)
			{
				BChar.HP = 0;
			}
		}
	}
}
