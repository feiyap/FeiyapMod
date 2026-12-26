using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class MissChainPBase : Skill_Extended
{
	public bool Fire;

	public bool BeforeFire;

	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_MissChain_Ex_P).Particle_Path;
		BeforeFire = false;
	}

	public void FireUse()
	{
		BattleSystem.DelayInputAfter(_FireUse());
	}

	public IEnumerator _FireUse()
	{
		yield return null;
		BChar.BuffRemove(GDEItemKeys.Buff_B_MissChain_P);
	}

	public virtual void FireOn()
	{
	}

	public virtual void FireOff()
	{
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		CheckFire();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		CheckFire();
		if (Fire != BeforeFire)
		{
			MySkill.MySkill.Description = new GDESkillData(MySkill.MySkill.KeyID).Description;
			if (Fire)
			{
				FireOn();
			}
			else
			{
				FireOff();
			}
			BeforeFire = Fire;
		}
	}

	public void CheckFire()
	{
		if (BChar.BuffFind(GDEItemKeys.Buff_B_MissChain_P))
		{
			Fire = true;
			SkillParticleOn();
		}
		else
		{
			Fire = false;
			SkillParticleOff();
		}
	}
}
