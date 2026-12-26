using System;
using System.Collections.Generic;
using ChronoArkMod.ModData;
using UnityEngine;

namespace GameDataEditor;

public class GDEStory_CharacterData : IGDEData
{
	private static string SchemaName = "Story_Character";

	private static string PublicKey = "Public";

	private bool _Public;

	private static string PhoenixKey = "Phoenix";

	private bool _Phoenix;

	private static string NameKey = "Name";

	private string _Name;

	private static string BirthdayKey = "Birthday";

	private string _Birthday;

	private static string HeightKey = "Height";

	private string _Height;

	private static string AgeKey = "Age";

	private string _Age;

	private static string HobbyKey = "Hobby";

	private string _Hobby;

	private static string PositionKey = "Position";

	private string _Position;

	private static string CommentKey = "Comment";

	private string _Comment;

	private static string EngNameKey = "EngName";

	private string _EngName;

	private static string Comment_WriterKey = "Comment_Writer";

	private string _Comment_Writer;

	private static string IDCardKey = "IDCard";

	private Sprite _IDCard;

	public string IDCard_Path;

	private static string SelectKey = "Select";

	private Sprite _Select;

	public string Select_Path;

	private static string DepartmentKey = "Department";

	private GDEStory_CharDepartmentData _Department;

	public bool Public
	{
		get
		{
			return _Public;
		}
		set
		{
			if (_Public != value)
			{
				_Public = value;
				GDEDataManager.SetBool(_key, PublicKey, _Public);
			}
		}
	}

	public bool Phoenix
	{
		get
		{
			return _Phoenix;
		}
		set
		{
			if (_Phoenix != value)
			{
				_Phoenix = value;
				GDEDataManager.SetBool(_key, PhoenixKey, _Phoenix);
			}
		}
	}

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			if (_Name != value)
			{
				_Name = value;
				GDEDataManager.SetString(_key, NameKey, _Name);
			}
		}
	}

	public string Birthday
	{
		get
		{
			return _Birthday;
		}
		set
		{
			if (_Birthday != value)
			{
				_Birthday = value;
				GDEDataManager.SetString(_key, BirthdayKey, _Birthday);
			}
		}
	}

	public string Height
	{
		get
		{
			return _Height;
		}
		set
		{
			if (_Height != value)
			{
				_Height = value;
				GDEDataManager.SetString(_key, HeightKey, _Height);
			}
		}
	}

	public string Age
	{
		get
		{
			return _Age;
		}
		set
		{
			if (_Age != value)
			{
				_Age = value;
				GDEDataManager.SetString(_key, AgeKey, _Age);
			}
		}
	}

	public string Hobby
	{
		get
		{
			return _Hobby;
		}
		set
		{
			if (_Hobby != value)
			{
				_Hobby = value;
				GDEDataManager.SetString(_key, HobbyKey, _Hobby);
			}
		}
	}

	public string Position
	{
		get
		{
			return _Position;
		}
		set
		{
			if (_Position != value)
			{
				_Position = value;
				GDEDataManager.SetString(_key, PositionKey, _Position);
			}
		}
	}

	public string Comment
	{
		get
		{
			return _Comment;
		}
		set
		{
			if (_Comment != value)
			{
				_Comment = value;
				GDEDataManager.SetString(_key, CommentKey, _Comment);
			}
		}
	}

	public string EngName
	{
		get
		{
			return _EngName;
		}
		set
		{
			if (_EngName != value)
			{
				_EngName = value;
				GDEDataManager.SetString(_key, EngNameKey, _EngName);
			}
		}
	}

	public string Comment_Writer
	{
		get
		{
			return _Comment_Writer;
		}
		set
		{
			if (_Comment_Writer != value)
			{
				_Comment_Writer = value;
				GDEDataManager.SetString(_key, Comment_WriterKey, _Comment_Writer);
			}
		}
	}

	private Sprite IDCard
	{
		get
		{
			return null;
		}
		set
		{
			if (_IDCard != value)
			{
				_IDCard = value;
			}
		}
	}

	private Sprite Select
	{
		get
		{
			return null;
		}
		set
		{
			if (_Select != value)
			{
				_Select = value;
			}
		}
	}

	public GDEStory_CharDepartmentData Department
	{
		get
		{
			return _Department;
		}
		set
		{
			if (_Department != value)
			{
				_Department = value;
				GDEDataManager.SetCustom(_key, DepartmentKey, _Department);
			}
		}
	}

	public GDEStory_CharacterData(string key)
		: base(key)
	{
		GDEDataManager.RegisterItem(this.SchemaName(), key);
	}

	public override Dictionary<string, object> SaveToDict()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_gdeSchema", "Story_Character");
		dictionary.Merge(true, Public.ToGDEDict(PublicKey));
		dictionary.Merge(true, Phoenix.ToGDEDict(PhoenixKey));
		dictionary.Merge(true, Name.ToGDEDict(NameKey));
		dictionary.Merge(true, Birthday.ToGDEDict(BirthdayKey));
		dictionary.Merge(true, Height.ToGDEDict(HeightKey));
		dictionary.Merge(true, Age.ToGDEDict(AgeKey));
		dictionary.Merge(true, Hobby.ToGDEDict(HobbyKey));
		dictionary.Merge(true, Position.ToGDEDict(PositionKey));
		dictionary.Merge(true, Comment.ToGDEDict(CommentKey));
		dictionary.Merge(true, EngName.ToGDEDict(EngNameKey));
		dictionary.Merge(true, Comment_Writer.ToGDEDict(Comment_WriterKey));
		dictionary.Merge(true, Department.ToGDEDict(DepartmentKey));
		return dictionary;
	}

	public override void UpdateCustomItems(bool rebuildKeyList)
	{
		GDEDataManager.UpdateItem(Department, rebuildKeyList);
		Department.UpdateCustomItems(rebuildKeyList);
	}

	public override void LoadFromDict(string dataKey, Dictionary<string, object> dict)
	{
		_key = dataKey;
		if (dict == null)
		{
			LoadFromSavedData(dataKey);
			return;
		}
		dict.TryGetBool(PublicKey, out _Public, _key);
		dict.TryGetBool(PhoenixKey, out _Phoenix, _key);
		dict.TryGetString(NameKey, out _Name, _key);
		dict.TryGetString(BirthdayKey, out _Birthday, _key);
		dict.TryGetString(HeightKey, out _Height, _key);
		dict.TryGetString(AgeKey, out _Age, _key);
		dict.TryGetString(HobbyKey, out _Hobby, _key);
		dict.TryGetString(PositionKey, out _Position, _key);
		dict.TryGetString(CommentKey, out _Comment, _key);
		dict.TryGetString(EngNameKey, out _EngName, _key);
		dict.TryGetString(Comment_WriterKey, out _Comment_Writer, _key);
		dict.TryGetString(IDCardKey, out IDCard_Path);
		dict.TryGetString(SelectKey, out Select_Path);
		dict.TryGetString(DepartmentKey, out var value);
		_Department = new GDEStory_CharDepartmentData(value);
		LoadFromSavedData(dataKey);
	}

	public override void LoadFromSavedData(string dataKey)
	{
		_key = dataKey;
		_Public = GDEDataManager.GetBool(_key, PublicKey, _Public);
		_Phoenix = GDEDataManager.GetBool(_key, PhoenixKey, _Phoenix);
		_Name = GDEDataManager.GetString(_key, NameKey, _Name);
		_Birthday = GDEDataManager.GetString(_key, BirthdayKey, _Birthday);
		_Height = GDEDataManager.GetString(_key, HeightKey, _Height);
		_Age = GDEDataManager.GetString(_key, AgeKey, _Age);
		_Hobby = GDEDataManager.GetString(_key, HobbyKey, _Hobby);
		_Position = GDEDataManager.GetString(_key, PositionKey, _Position);
		_Comment = GDEDataManager.GetString(_key, CommentKey, _Comment);
		_EngName = GDEDataManager.GetString(_key, EngNameKey, _EngName);
		_Comment_Writer = GDEDataManager.GetString(_key, Comment_WriterKey, _Comment_Writer);
		IDCard_Path = ModInfo.GetSpritePath(_key, IDCardKey, IDCard_Path);
		Select_Path = ModInfo.GetSpritePath(_key, SelectKey, Select_Path);
		_Department = GDEDataManager.GetCustom(_key, DepartmentKey, _Department);
	}

	public GDEStory_CharacterData ShallowClone()
	{
		string key = Guid.NewGuid().ToString();
		OriginalKey = _key;
		GDEStory_CharacterData obj = new GDEStory_CharacterData(key)
		{
			Public = Public,
			Phoenix = Phoenix,
			Name = Name,
			Birthday = Birthday,
			Height = Height,
			Age = Age,
			Hobby = Hobby,
			Position = Position,
			Comment = Comment,
			EngName = EngName,
			Comment_Writer = Comment_Writer
		};
		GDEDataManager.Get(_key, out var _);
		obj.IDCard_Path = IDCard_Path;
		obj.Select_Path = Select_Path;
		obj.Department = Department;
		return obj;
	}

	public GDEStory_CharacterData DeepClone()
	{
		GDEStory_CharacterData gDEStory_CharacterData = ShallowClone();
		gDEStory_CharacterData.Department = Department.DeepClone();
		return gDEStory_CharacterData;
	}

	public void Reset_Public()
	{
		GDEDataManager.ResetToDefault(_key, PublicKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(PublicKey, out _Public, _key);
	}

	public void Reset_Phoenix()
	{
		GDEDataManager.ResetToDefault(_key, PhoenixKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetBool(PhoenixKey, out _Phoenix, _key);
	}

	public void Reset_Name()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(NameKey, out _Name, _key);
	}

	public void Reset_Birthday()
	{
		GDEDataManager.ResetToDefault(_key, BirthdayKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(BirthdayKey, out _Birthday, _key);
	}

	public void Reset_Height()
	{
		GDEDataManager.ResetToDefault(_key, HeightKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(HeightKey, out _Height, _key);
	}

	public void Reset_Age()
	{
		GDEDataManager.ResetToDefault(_key, AgeKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(AgeKey, out _Age, _key);
	}

	public void Reset_Hobby()
	{
		GDEDataManager.ResetToDefault(_key, HobbyKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(HobbyKey, out _Hobby, _key);
	}

	public void Reset_Position()
	{
		GDEDataManager.ResetToDefault(_key, PositionKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(PositionKey, out _Position, _key);
	}

	public void Reset_Comment()
	{
		GDEDataManager.ResetToDefault(_key, CommentKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(CommentKey, out _Comment, _key);
	}

	public void Reset_EngName()
	{
		GDEDataManager.ResetToDefault(_key, EngNameKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(EngNameKey, out _EngName, _key);
	}

	public void Reset_Comment_Writer()
	{
		GDEDataManager.ResetToDefault(_key, Comment_WriterKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(Comment_WriterKey, out _Comment_Writer, _key);
	}

	public void Reset_IDCard()
	{
		GDEDataManager.ResetToDefault(_key, IDCardKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(IDCardKey, out _IDCard, _key);
	}

	public void Reset_Select()
	{
		GDEDataManager.ResetToDefault(_key, SelectKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetSprite(SelectKey, out _Select, _key);
	}

	public void Reset_Department()
	{
		GDEDataManager.ResetToDefault(_key, DepartmentKey);
		GDEDataManager.Get(_key, out var data);
		data.TryGetString(DepartmentKey, out var value);
		_Department = new GDEStory_CharDepartmentData(value);
		Department.ResetAll();
	}

	public void ResetAll()
	{
		GDEDataManager.ResetToDefault(_key, NameKey);
		GDEDataManager.ResetToDefault(_key, BirthdayKey);
		GDEDataManager.ResetToDefault(_key, HeightKey);
		GDEDataManager.ResetToDefault(_key, AgeKey);
		GDEDataManager.ResetToDefault(_key, HobbyKey);
		GDEDataManager.ResetToDefault(_key, PositionKey);
		GDEDataManager.ResetToDefault(_key, CommentKey);
		GDEDataManager.ResetToDefault(_key, DepartmentKey);
		GDEDataManager.ResetToDefault(_key, EngNameKey);
		GDEDataManager.ResetToDefault(_key, IDCardKey);
		GDEDataManager.ResetToDefault(_key, SelectKey);
		GDEDataManager.ResetToDefault(_key, PublicKey);
		GDEDataManager.ResetToDefault(_key, PhoenixKey);
		GDEDataManager.ResetToDefault(_key, Comment_WriterKey);
		Reset_Department();
		GDEDataManager.Get(_key, out var data);
		LoadFromDict(_key, data);
	}
}
