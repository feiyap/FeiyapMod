using System.Collections;
using GameDataEditor;
using UnityEngine;

public class S_BombClown_B_0 : Skill_Extended
{
	private bool terms;

	public override void Init()
	{
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_BombClown_P_Ex).Particle_Path;
		base.Init();
		terms = false;
		SkillParticleNoTooltip = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		SkillParticleOn();
		if (MySkill.MyButton.ManaView)
		{
			MySkill.MyButton.ManaView = false;
		}
	}

	public override void TickUpdate()
	{
		base.TickUpdate();
		if (!terms && BattleSystem.instance.AllyTeam.Skills.Count >= 1 && MySkill.MyButton.gameObject != null && BattleSystem.instance.AllyTeam.Skills[0] == MySkill && !MySkill.MyButton.AlreadyWasted)
		{
			BattleSystem.DelayInputAfter(Del());
			terms = true;
		}
	}

	public override bool Terms()
	{
		if (BattleSystem.instance.ActWindow.On && BattleSystem.instance.DelayWait)
		{
			return true;
		}
		return terms;
	}

	public IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		if (!MySkill.MyButton.AlreadyWasted)
		{
			yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ForceAction(Skill.TempSkill(GDEItemKeys.Skill_S_BombClown_B_1, BChar.MyTeam.DummyChar, BChar.MyTeam), BChar, UseButton: false, Debuff: false, Quick: false));
		}
		try
		{
			MySkill.Except();
		}
		catch
		{
		}
	}
}
