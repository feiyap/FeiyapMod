namespace ChronoArkMod.Template;

public abstract class CustomBuffGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private bool _Debuff;

	private string _Name = "";

	private string _ClassName = "";

	private float _LifeTime;

	private int _MaxStack;

	private string _Icon = "";

	private bool _Hide;

	private string _Description = "";

	private bool _Cantdisable;

	private string _Tick = "null";

	private int _Barrier;

	private string _AllyBuffEffect = "";

	private string _EnemyBuffEffect = "";

	private string _BuffTag = "null";

	private int _TagPer;

	private bool _Caution;

	private string _BuffSoundEffect = "";

	private bool _IsFieldBuff;

	private bool _UseSkillDebuff;

	private bool _TauntStat;

	public bool Debuff
	{
		get
		{
			gdata["Debuff"] = _Debuff;
			return _Debuff;
		}
		set
		{
			_Debuff = value;
			gdata["Debuff"] = value;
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

	public string ClassName
	{
		get
		{
			gdata["ClassName"] = _ClassName;
			return _ClassName;
		}
		set
		{
			_ClassName = value;
			gdata["ClassName"] = value;
		}
	}

	public float LifeTime
	{
		get
		{
			gdata["LifeTime"] = _LifeTime;
			return _LifeTime;
		}
		set
		{
			_LifeTime = value;
			gdata["LifeTime"] = value;
		}
	}

	public int MaxStack
	{
		get
		{
			gdata["MaxStack"] = _MaxStack;
			return _MaxStack;
		}
		set
		{
			_MaxStack = value;
			gdata["MaxStack"] = value;
		}
	}

	public string Icon
	{
		get
		{
			gdata["Icon"] = _Icon;
			return _Icon;
		}
		set
		{
			_Icon = value;
			gdata["Icon"] = value;
		}
	}

	public bool Hide
	{
		get
		{
			gdata["Hide"] = _Hide;
			return _Hide;
		}
		set
		{
			_Hide = value;
			gdata["Hide"] = value;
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

	public bool Cantdisable
	{
		get
		{
			gdata["Cantdisable"] = _Cantdisable;
			return _Cantdisable;
		}
		set
		{
			_Cantdisable = value;
			gdata["Cantdisable"] = value;
		}
	}

	public string Tick
	{
		get
		{
			gdata["Tick"] = _Tick;
			return _Tick;
		}
		set
		{
			_Tick = value;
			gdata["Tick"] = value;
		}
	}

	public int Barrier
	{
		get
		{
			gdata["Barrier"] = _Barrier;
			return _Barrier;
		}
		set
		{
			_Barrier = value;
			gdata["Barrier"] = value;
		}
	}

	public string AllyBuffEffect
	{
		get
		{
			gdata["AllyBuffEffect"] = _AllyBuffEffect;
			return _AllyBuffEffect;
		}
		set
		{
			_AllyBuffEffect = value;
			gdata["AllyBuffEffect"] = value;
		}
	}

	public string EnemyBuffEffect
	{
		get
		{
			gdata["EnemyBuffEffect"] = _EnemyBuffEffect;
			return _EnemyBuffEffect;
		}
		set
		{
			_EnemyBuffEffect = value;
			gdata["EnemyBuffEffect"] = value;
		}
	}

	public string BuffTag
	{
		get
		{
			gdata["BuffTag"] = _BuffTag;
			return _BuffTag;
		}
		set
		{
			_BuffTag = value;
			gdata["BuffTag"] = value;
		}
	}

	public int TagPer
	{
		get
		{
			gdata["TagPer"] = _TagPer;
			return _TagPer;
		}
		set
		{
			_TagPer = value;
			gdata["TagPer"] = value;
		}
	}

	public bool Caution
	{
		get
		{
			gdata["Caution"] = _Caution;
			return _Caution;
		}
		set
		{
			_Caution = value;
			gdata["Caution"] = value;
		}
	}

	public string BuffSoundEffect
	{
		get
		{
			gdata["BuffSoundEffect"] = _BuffSoundEffect;
			return _BuffSoundEffect;
		}
		set
		{
			_BuffSoundEffect = value;
			gdata["BuffSoundEffect"] = value;
		}
	}

	public bool IsFieldBuff
	{
		get
		{
			gdata["IsFieldBuff"] = _IsFieldBuff;
			return _IsFieldBuff;
		}
		set
		{
			_IsFieldBuff = value;
			gdata["IsFieldBuff"] = value;
		}
	}

	public bool UseSkillDebuff
	{
		get
		{
			gdata["UseSkillDebuff"] = _UseSkillDebuff;
			return _UseSkillDebuff;
		}
		set
		{
			_UseSkillDebuff = value;
			gdata["UseSkillDebuff"] = value;
		}
	}

	public bool TauntStat
	{
		get
		{
			gdata["TauntStat"] = _TauntStat;
			return _TauntStat;
		}
		set
		{
			_TauntStat = value;
			gdata["TauntStat"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "Buff";
	}
}
