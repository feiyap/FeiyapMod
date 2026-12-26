using System.Collections.Generic;

namespace ChronoArkMod.Template;

public abstract class CustomSkillGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private int _UseAp;

	private string _Target = "null";

	private string _Particle = "";

	private string _Effect_Target = "null";

	private string _Effect_Self = "null";

	private string _Name = "";

	private string _KeyID = "";

	private string _Category = "null";

	private bool _NODOD;

	private string _Description = "";

	private List<string> _SkillExtended = new List<string>();

	private int _AutoDelete;

	private bool _NotCount;

	private bool _ViewBuff;

	private List<string> _SKillExtendedItem = new List<string>();

	private bool _NotChuck;

	private bool _HealSkill;

	private bool _Disposable;

	private string _User = "";

	private List<string> _PlusViewBuffList = new List<string>();

	private bool _Lock;

	private bool _NoDrop;

	private bool _IgnoreTaunt;

	private string _Image_2 = "";

	private string _Image_1 = "";

	private string _Image_0 = "";

	private bool _Except;

	private bool _NoBasicSkill;

	private bool _Basic;

	private List<string> _PlusKeyWords = new List<string>();

	private int _Counting;

	private bool _Track;

	private bool _Rare;

	private string _LucyPartyDraw = "";

	private bool _EnemyPreview;

	private string _PlusSkillView = "";

	private int _EnemySkillSpeed;

	private bool _UnknownTarget;

	private bool _Fatal;

	private bool _SpecialUnlock;

	private List<string> _SubParticle = new List<string>();

	private bool _VFX;

	public int UseAp
	{
		get
		{
			gdata["UseAp"] = _UseAp;
			return _UseAp;
		}
		set
		{
			_UseAp = value;
			gdata["UseAp"] = value;
		}
	}

	public string Target
	{
		get
		{
			gdata["Target"] = _Target;
			return _Target;
		}
		set
		{
			_Target = value;
			gdata["Target"] = value;
		}
	}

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

	public string Effect_Target
	{
		get
		{
			gdata["Effect_Target"] = _Effect_Target;
			return _Effect_Target;
		}
		set
		{
			_Effect_Target = value;
			gdata["Effect_Target"] = value;
		}
	}

	public string Effect_Self
	{
		get
		{
			gdata["Effect_Self"] = _Effect_Self;
			return _Effect_Self;
		}
		set
		{
			_Effect_Self = value;
			gdata["Effect_Self"] = value;
		}
	}

	public string Name
	{
		get
		{
			gdata["Name"] = _Name;
			return _Name;
		}
		set
		{
			_Name = value;
			gdata["Name"] = value;
		}
	}

	public string KeyID
	{
		get
		{
			gdata["KeyID"] = _KeyID;
			return _KeyID;
		}
		set
		{
			_KeyID = value;
			gdata["KeyID"] = value;
		}
	}

	public string Category
	{
		get
		{
			gdata["Category"] = _Category;
			return _Category;
		}
		set
		{
			_Category = value;
			gdata["Category"] = value;
		}
	}

	public bool NODOD
	{
		get
		{
			gdata["NODOD"] = _NODOD;
			return _NODOD;
		}
		set
		{
			_NODOD = value;
			gdata["NODOD"] = value;
		}
	}

	public string Description
	{
		get
		{
			gdata["Description"] = _Description;
			return _Description;
		}
		set
		{
			_Description = value;
			gdata["Description"] = value;
		}
	}

	public List<string> SkillExtended
	{
		get
		{
			gdata["SkillExtended"] = _SkillExtended;
			return _SkillExtended;
		}
		set
		{
			_SkillExtended = value;
			gdata["SkillExtended"] = value;
		}
	}

	public int AutoDelete
	{
		get
		{
			gdata["AutoDelete"] = _AutoDelete;
			return _AutoDelete;
		}
		set
		{
			_AutoDelete = value;
			gdata["AutoDelete"] = value;
		}
	}

	public bool NotCount
	{
		get
		{
			gdata["NotCount"] = _NotCount;
			return _NotCount;
		}
		set
		{
			_NotCount = value;
			gdata["NotCount"] = value;
		}
	}

	public bool ViewBuff
	{
		get
		{
			gdata["ViewBuff"] = _ViewBuff;
			return _ViewBuff;
		}
		set
		{
			_ViewBuff = value;
			gdata["ViewBuff"] = value;
		}
	}

	public List<string> SKillExtendedItem
	{
		get
		{
			gdata["SKillExtendedItem"] = _SKillExtendedItem;
			return _SKillExtendedItem;
		}
		set
		{
			_SKillExtendedItem = value;
			gdata["SKillExtendedItem"] = value;
		}
	}

	public bool NotChuck
	{
		get
		{
			gdata["NotChuck"] = _NotChuck;
			return _NotChuck;
		}
		set
		{
			_NotChuck = value;
			gdata["NotChuck"] = value;
		}
	}

	public bool HealSkill
	{
		get
		{
			gdata["HealSkill"] = _HealSkill;
			return _HealSkill;
		}
		set
		{
			_HealSkill = value;
			gdata["HealSkill"] = value;
		}
	}

	public bool Disposable
	{
		get
		{
			gdata["Disposable"] = _Disposable;
			return _Disposable;
		}
		set
		{
			_Disposable = value;
			gdata["Disposable"] = value;
		}
	}

	public string User
	{
		get
		{
			gdata["User"] = _User;
			return _User;
		}
		set
		{
			_User = value;
			gdata["User"] = value;
		}
	}

	public List<string> PlusViewBuffList
	{
		get
		{
			gdata["PlusViewBuffList"] = _PlusViewBuffList;
			return _PlusViewBuffList;
		}
		set
		{
			_PlusViewBuffList = value;
			gdata["PlusViewBuffList"] = value;
		}
	}

	public bool Lock
	{
		get
		{
			gdata["Lock"] = _Lock;
			return _Lock;
		}
		set
		{
			_Lock = value;
			gdata["Lock"] = value;
		}
	}

	public bool NoDrop
	{
		get
		{
			gdata["NoDrop"] = _NoDrop;
			return _NoDrop;
		}
		set
		{
			_NoDrop = value;
			gdata["NoDrop"] = value;
		}
	}

	public bool IgnoreTaunt
	{
		get
		{
			gdata["IgnoreTaunt"] = _IgnoreTaunt;
			return _IgnoreTaunt;
		}
		set
		{
			_IgnoreTaunt = value;
			gdata["IgnoreTaunt"] = value;
		}
	}

	public string Image_2
	{
		get
		{
			gdata["Image_2"] = _Image_2;
			return _Image_2;
		}
		set
		{
			_Image_2 = value;
			gdata["Image_2"] = value;
		}
	}

	public string Image_1
	{
		get
		{
			gdata["Image_1"] = _Image_1;
			return _Image_1;
		}
		set
		{
			_Image_1 = value;
			gdata["Image_1"] = value;
		}
	}

	public string Image_0
	{
		get
		{
			gdata["Image_0"] = _Image_0;
			return _Image_0;
		}
		set
		{
			_Image_0 = value;
			gdata["Image_0"] = value;
		}
	}

	public bool Except
	{
		get
		{
			gdata["Except"] = _Except;
			return _Except;
		}
		set
		{
			_Except = value;
			gdata["Except"] = value;
		}
	}

	public bool NoBasicSkill
	{
		get
		{
			gdata["NoBasicSkill"] = _NoBasicSkill;
			return _NoBasicSkill;
		}
		set
		{
			_NoBasicSkill = value;
			gdata["NoBasicSkill"] = value;
		}
	}

	public bool Basic
	{
		get
		{
			gdata["Basic"] = _Basic;
			return _Basic;
		}
		set
		{
			_Basic = value;
			gdata["Basic"] = value;
		}
	}

	public List<string> PlusKeyWords
	{
		get
		{
			gdata["PlusKeyWords"] = _PlusKeyWords;
			return _PlusKeyWords;
		}
		set
		{
			_PlusKeyWords = value;
			gdata["PlusKeyWords"] = value;
		}
	}

	public int Counting
	{
		get
		{
			gdata["Counting"] = _Counting;
			return _Counting;
		}
		set
		{
			_Counting = value;
			gdata["Counting"] = value;
		}
	}

	public bool Track
	{
		get
		{
			gdata["Track"] = _Track;
			return _Track;
		}
		set
		{
			_Track = value;
			gdata["Track"] = value;
		}
	}

	public bool Rare
	{
		get
		{
			gdata["Rare"] = _Rare;
			return _Rare;
		}
		set
		{
			_Rare = value;
			gdata["Rare"] = value;
		}
	}

	public string LucyPartyDraw
	{
		get
		{
			gdata["LucyPartyDraw"] = _LucyPartyDraw;
			return _LucyPartyDraw;
		}
		set
		{
			_LucyPartyDraw = value;
			gdata["LucyPartyDraw"] = value;
		}
	}

	public bool EnemyPreview
	{
		get
		{
			gdata["EnemyPreview"] = _EnemyPreview;
			return _EnemyPreview;
		}
		set
		{
			_EnemyPreview = value;
			gdata["EnemyPreview"] = value;
		}
	}

	public string PlusSkillView
	{
		get
		{
			gdata["PlusSkillView"] = _PlusSkillView;
			return _PlusSkillView;
		}
		set
		{
			_PlusSkillView = value;
			gdata["PlusSkillView"] = value;
		}
	}

	public int EnemySkillSpeed
	{
		get
		{
			gdata["EnemySkillSpeed"] = _EnemySkillSpeed;
			return _EnemySkillSpeed;
		}
		set
		{
			_EnemySkillSpeed = value;
			gdata["EnemySkillSpeed"] = value;
		}
	}

	public bool UnknownTarget
	{
		get
		{
			gdata["UnknownTarget"] = _UnknownTarget;
			return _UnknownTarget;
		}
		set
		{
			_UnknownTarget = value;
			gdata["UnknownTarget"] = value;
		}
	}

	public bool Fatal
	{
		get
		{
			gdata["Fatal"] = _Fatal;
			return _Fatal;
		}
		set
		{
			_Fatal = value;
			gdata["Fatal"] = value;
		}
	}

	public bool SpecialUnlock
	{
		get
		{
			gdata["SpecialUnlock"] = _SpecialUnlock;
			return _SpecialUnlock;
		}
		set
		{
			_SpecialUnlock = value;
			gdata["SpecialUnlock"] = value;
		}
	}

	public List<string> SubParticle
	{
		get
		{
			gdata["SubParticle"] = _SubParticle;
			return _SubParticle;
		}
		set
		{
			_SubParticle = value;
			gdata["SubParticle"] = value;
		}
	}

	public bool VFX
	{
		get
		{
			gdata["VFX"] = _VFX;
			return _VFX;
		}
		set
		{
			_VFX = value;
			gdata["VFX"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "Skill";
	}
}
