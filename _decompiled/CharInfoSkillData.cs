using System;
using System.Xml.Serialization;
using ChronoArkMod;
using GameDataEditor;
using UnityEngine;

public class CharInfoSkillData
{
	[XmlIgnore]
	public GDESkillData SkillInfo;

	public Skill_Extended SKillExtended;

	private int _Seed;

	public int Seed
	{
		get
		{
			return _Seed;
		}
		private set
		{
			_Seed = value;
		}
	}

	public CharInfoSkillData()
	{
		int num = UnityEngine.Random.Range(0, 100000);
		string text = DateTime.Now.ToString() + num;
		Seed = text.GetHashCode();
	}

	public CharInfoSkillData(GDESkillData MainSkill)
	{
		SkillInfo = MainSkill;
		SKillExtended = null;
		string text = "";
		if (MainSkill != null && !MainSkill.KeyID.IsNullOrEmpty())
		{
			text = MainSkill.KeyID;
		}
		int num = UnityEngine.Random.Range(0, 100000);
		string text2 = text + DateTime.Now.ToString() + num;
		Seed = text2.GetHashCode();
	}

	public CharInfoSkillData(string MainSkill)
	{
		SkillInfo = new GDESkillData(MainSkill);
		SKillExtended = null;
		string text = "";
		if (!MainSkill.IsNullOrEmpty())
		{
			text = MainSkill;
		}
		int num = UnityEngine.Random.Range(0, 100000);
		string text2 = text + DateTime.Now.ToString() + num;
		Seed = text2.GetHashCode();
	}

	public CharInfoSkillData(Data_Skill skill)
	{
		SkillInfo = new GDESkillData(skill.SkillKey);
		SkillInfo.KeyID = skill.SkillKey;
		if (!string.IsNullOrEmpty(skill.ExtendedKey))
		{
			SKillExtended = Skill_Extended.DataToExtended(skill.ExtendedKey);
		}
		Seed = skill.Seed;
	}

	public void CopyData(Skill Target)
	{
		if (Target.CharinfoSkilldata != null && Target.CharinfoSkilldata.Seed != 0)
		{
			Seed = Target.CharinfoSkilldata.Seed;
			if (Target.CharinfoSkilldata.SKillExtended != null)
			{
				SKillExtended = Target.CharinfoSkilldata.SKillExtended;
			}
		}
	}

	public void CopyData(CharInfoSkillData Target)
	{
		if (Target != null && Target.Seed != 0)
		{
			Seed = Target.Seed;
			if (Target.SKillExtended != null)
			{
				SKillExtended = Target.SKillExtended;
			}
		}
	}

	public Skill CreateSkill(BattleChar bc, BattleTeam team)
	{
		Skill skill = new Skill();
		if (SkillInfo != null)
		{
			skill.Init(SkillInfo, bc, team);
			skill = skill.CloneSkill();
			skill.CharinfoSkilldata.CopyData(this);
		}
		return skill;
	}

	public override bool Equals(object obj)
	{
		if (obj == null || GetType() != obj.GetType())
		{
			return false;
		}
		return Seed == ((CharInfoSkillData)obj).Seed;
	}

	public override int GetHashCode()
	{
		return Seed;
	}

	public static bool operator ==(CharInfoSkillData c1, CharInfoSkillData c2)
	{
		if ((object)c1 == c2)
		{
			return true;
		}
		if ((object)c1 == null || (object)c2 == null)
		{
			return false;
		}
		return c1.Seed == c2.Seed;
	}

	public static bool operator !=(CharInfoSkillData c1, CharInfoSkillData c2)
	{
		return !(c1 == c2);
	}

	public CharInfoSkillData DeepClone()
	{
		if (SkillInfo != null)
		{
			CharInfoSkillData charInfoSkillData = new CharInfoSkillData(SkillInfo);
			if (SKillExtended != null)
			{
				charInfoSkillData.SKillExtended = Skill_Extended.DataToExtended(SKillExtended.Data.Key);
			}
			charInfoSkillData.Seed = Seed;
			return charInfoSkillData;
		}
		return null;
	}
}
