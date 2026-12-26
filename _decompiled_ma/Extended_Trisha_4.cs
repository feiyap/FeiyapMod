using System.Collections.Generic;
using GameDataEditor;

public class Extended_Trisha_4 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&name", BChar.Info.Name);
	}

	public override void FixedUpdate()
	{
		if (BChar.MyTeam.Skills.Find((Skill a) => a.Master == BChar && a != MySkill) == null && BChar.MyTeam.Skills_Deck.Find((Skill a) => a.Master == BChar) != null)
		{
			SkillParticleOn();
		}
		else
		{
			SkillParticleOff();
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<Buff> buffs = Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.DOT, IsDisable: true);
		if (buffs.Count >= 1)
		{
			buffs.Random(BChar.GetRandomClass().Main).SelfDestroy();
		}
		if (BChar.MyTeam.Skills.Find((Skill a) => a.Master == BChar && a != MySkill) == null && BChar.MyTeam.Skills_Deck.Find((Skill a) => a.Master == BChar) != null)
		{
			BChar.MyTeam.ForceDraw(BChar.MyTeam.Skills_Deck.Find((Skill a) => a.Master == BChar));
		}
	}
}
