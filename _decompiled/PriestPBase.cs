using GameDataEditor;
using I2.Loc;

public class PriestPBase : Skill_Extended
{
	public bool PassiveDraw;

	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Priest_Ex_P).Particle_Path;
	}

	public override void FixedUpdate()
	{
		if (PassiveDraw)
		{
			SkillParticleOn();
		}
		else
		{
			SkillParticleOff();
		}
	}

	public override string DescExtended(string desc)
	{
		desc = ((!PassiveDraw) ? desc.Replace("<color=#FF5151FF>" + ScriptLocalization.CharText_Pressel.Oracle + "</color>", ScriptLocalization.CharText_Pressel.Oracle + " ") : desc.Replace(ScriptLocalization.CharText_Pressel.Oracle + " ", "<color=#FF5151FF>" + ScriptLocalization.CharText_Pressel.Oracle + " </color>"));
		return base.DescExtended(desc);
	}
}
