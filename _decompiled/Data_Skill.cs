public struct Data_Skill
{
	public string SkillKey;

	public string ExtendedKey;

	public int Seed;

	public override bool Equals(object obj)
	{
		if (obj != null && obj is Data_Skill data_Skill)
		{
			if (Seed == data_Skill.Seed && SkillKey == data_Skill.SkillKey)
			{
				return ExtendedKey == data_Skill.ExtendedKey;
			}
			return false;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Seed;
	}

	public static bool operator ==(Data_Skill d1, Data_Skill d2)
	{
		if ((object)d1 == (object)d2)
		{
			return true;
		}
		if ((object)d1 == null || (object)d2 == null)
		{
			return false;
		}
		if (d1.Seed == d2.Seed && d1.SkillKey == d2.SkillKey)
		{
			return d1.ExtendedKey == d2.ExtendedKey;
		}
		return false;
	}

	public static bool operator !=(Data_Skill d1, Data_Skill d2)
	{
		return !(d1 == d2);
	}
}
