using System.Collections.Generic;
using UnityEngine;

namespace ChronoArkMod.Template;

public abstract class CustomEnemyQueueGDE<Mod> : CustomGDE<Mod> where Mod : ModDefinition
{
	private List<string> _Enemys = new List<string>();

	private List<Vector3> _Pos = new List<Vector3>();

	private string _BattleReward = "null";

	private bool _Lock;

	private bool _UseCustomPosition;

	private List<string> _Wave2 = new List<string>();

	private List<string> _Wave3 = new List<string>();

	private int _Wave2Turn;

	private int _Wave3Turn;

	private int _CustomeFogTurn;

	private bool _CustomBGM;

	private string _BattleExtended = "";

	private string _DialogueObject = "";

	public List<string> Enemys
	{
		get
		{
			gdata["Enemys"] = _Enemys;
			return _Enemys;
		}
		set
		{
			_Enemys = value;
			gdata["Enemys"] = value;
		}
	}

	public List<Vector3> Pos
	{
		get
		{
			gdata["Pos"] = _Pos;
			return _Pos;
		}
		set
		{
			_Pos = value;
			gdata["Pos"] = value;
		}
	}

	public string BattleReward
	{
		get
		{
			gdata["BattleReward"] = _BattleReward;
			return _BattleReward;
		}
		set
		{
			_BattleReward = value;
			gdata["BattleReward"] = value;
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

	public bool UseCustomPosition
	{
		get
		{
			gdata["UseCustomPosition"] = _UseCustomPosition;
			return _UseCustomPosition;
		}
		set
		{
			_UseCustomPosition = value;
			gdata["UseCustomPosition"] = value;
		}
	}

	public List<string> Wave2
	{
		get
		{
			gdata["Wave2"] = _Wave2;
			return _Wave2;
		}
		set
		{
			_Wave2 = value;
			gdata["Wave2"] = value;
		}
	}

	public List<string> Wave3
	{
		get
		{
			gdata["Wave3"] = _Wave3;
			return _Wave3;
		}
		set
		{
			_Wave3 = value;
			gdata["Wave3"] = value;
		}
	}

	public int Wave2Turn
	{
		get
		{
			gdata["Wave2Turn"] = _Wave2Turn;
			return _Wave2Turn;
		}
		set
		{
			_Wave2Turn = value;
			gdata["Wave2Turn"] = value;
		}
	}

	public int Wave3Turn
	{
		get
		{
			gdata["Wave3Turn"] = _Wave3Turn;
			return _Wave3Turn;
		}
		set
		{
			_Wave3Turn = value;
			gdata["Wave3Turn"] = value;
		}
	}

	public int CustomeFogTurn
	{
		get
		{
			gdata["CustomeFogTurn"] = _CustomeFogTurn;
			return _CustomeFogTurn;
		}
		set
		{
			_CustomeFogTurn = value;
			gdata["CustomeFogTurn"] = value;
		}
	}

	public bool CustomBGM
	{
		get
		{
			gdata["CustomBGM"] = _CustomBGM;
			return _CustomBGM;
		}
		set
		{
			_CustomBGM = value;
			gdata["CustomBGM"] = value;
		}
	}

	public string BattleExtended
	{
		get
		{
			gdata["BattleExtended"] = _BattleExtended;
			return _BattleExtended;
		}
		set
		{
			_BattleExtended = value;
			gdata["BattleExtended"] = value;
		}
	}

	public string DialogueObject
	{
		get
		{
			gdata["DialogueObject"] = _DialogueObject;
			return _DialogueObject;
		}
		set
		{
			_DialogueObject = value;
			gdata["DialogueObject"] = value;
		}
	}

	internal override string GetSchema()
	{
		return "EnemyQueue";
	}
}
