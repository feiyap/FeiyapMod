using System.Collections.Generic;

namespace ChronoArkMod.Template;

public abstract class CustomVFXSkillGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private string _Particle = "";

	private List<string> _SkillImage = new List<string>();

	private string _MySkill = "null";

	private bool _IsPlusSkill;

	public string Particle
	{
		get
		{
			gdata["Particle"] = _Particle;
			return _Particle;
		}
		set
		{
			_Particle = value;
			gdata["Particle"] = value;
		}
	}

	public List<string> SkillImage
	{
		get
		{
			gdata["SkillImage"] = _SkillImage;
			return _SkillImage;
		}
		set
		{
			_SkillImage = value;
			gdata["SkillImage"] = value;
		}
	}

	public string MySkill
	{
		get
		{
			gdata["MySkill"] = _MySkill;
			return _MySkill;
		}
		set
		{
			_MySkill = value;
			gdata["MySkill"] = value;
		}
	}

	public bool IsPlusSkill
	{
		get
		{
			gdata["IsPlusSkill"] = _IsPlusSkill;
			return _IsPlusSkill;
		}
		set
		{
			_IsPlusSkill = value;
			gdata["IsPlusSkill"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "VFXSkill";
	}
}
