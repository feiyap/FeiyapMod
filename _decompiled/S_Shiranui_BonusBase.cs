using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class S_Shiranui_BonusBase : Skill_Extended
{
	public bool isRelicSkill;

	public override void DiscardSingle(bool Click)
	{
		if (isRelicSkill)
		{
			return;
		}
		foreach (BattleChar @char in BattleSystem.instance.AllyTeam.Chars)
		{
			if (@char.Info.KeyData == GDEItemKeys.Character_AllyDoll)
			{
				@char.BuffAdd(GDEItemKeys.Buff_B_AllyDoll_Hp0Effect, BChar);
			}
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		bool flag = false;
		flag = Targets[0].HP < 16;
		if (isRelicSkill)
		{
			Targets[0].Damage(Targets[0], 10, Cri: false, Pain: true, NOEFFECT: false, 0, IgnoreHealingPro: false, HealingPro: false, OnlyUnscaleTime: true);
		}
		else
		{
			Targets[0].Damage(BattleSystem.instance.DummyCharEnemy, 15, Cri: false, Pain: false, NOEFFECT: false, 0, IgnoreHealingPro: false, HealingPro: false, OnlyUnscaleTime: true);
		}
		BattleSystem.DelayInput(Del(Targets[0], flag));
	}

	public virtual IEnumerator Del(BattleChar bc, bool NOHP)
	{
		yield break;
	}

	public override bool TargetSelectExcept(BattleChar ExceptTarget)
	{
		if (isRelicSkill)
		{
			return base.TargetSelectExcept(ExceptTarget);
		}
		if (SaveManager.Difficalty == 2 && ExceptTarget.Info.KeyData == GDEItemKeys.Character_AllyDoll)
		{
			return true;
		}
		return base.TargetSelectExcept(ExceptTarget);
	}
}
