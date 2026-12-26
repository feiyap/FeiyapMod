using System.Collections.Generic;
using UnityEngine;

namespace GameDataEditor;

public static class ToGDEDictExtensions
{
	public static object ToDictValue(this bool variable)
	{
		return variable;
	}

	public static Dictionary<string, object> ToGDEDict(this bool variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.Bool.ToString()
			},
			{
				fieldName,
				variable.ToDictValue()
			}
		};
	}

	public static object ToDictValue(this int variable)
	{
		return variable;
	}

	public static Dictionary<string, object> ToGDEDict(this int variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.Int.ToString()
			},
			{
				fieldName,
				variable.ToDictValue()
			}
		};
	}

	public static object ToDictValue(this float variable)
	{
		return variable;
	}

	public static Dictionary<string, object> ToGDEDict(this float variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.Float.ToString()
			},
			{
				fieldName,
				variable.ToDictValue()
			}
		};
	}

	public static object ToDictValue(this string variable)
	{
		return variable;
	}

	public static Dictionary<string, object> ToGDEDict(this string variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.String.ToString()
			},
			{
				fieldName,
				variable.ToDictValue()
			}
		};
	}

	public static object ToDictValue(this Vector2 variable)
	{
		return new Dictionary<string, object>
		{
			{ "x", variable.x },
			{ "y", variable.y }
		};
	}

	public static Dictionary<string, object> ToGDEDict(this Vector2 variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.Vector2.ToString()
			},
			{
				fieldName,
				variable.ToDictValue()
			}
		};
	}

	public static object ToDictValue(this Vector3 variable)
	{
		return new Dictionary<string, object>
		{
			{ "x", variable.x },
			{ "y", variable.y },
			{ "z", variable.z }
		};
	}

	public static Dictionary<string, object> ToGDEDict(this Vector3 variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.Vector3.ToString()
			},
			{
				fieldName,
				variable.ToDictValue()
			}
		};
	}

	public static object ToDictValue(this Vector4 variable)
	{
		return new Dictionary<string, object>
		{
			{ "x", variable.x },
			{ "y", variable.y },
			{ "z", variable.z },
			{ "w", variable.w }
		};
	}

	public static Dictionary<string, object> ToGDEDict(this Vector4 variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.Vector4.ToString()
			},
			{
				fieldName,
				variable.ToDictValue()
			}
		};
	}

	public static object ToDictValue(this Color variable)
	{
		return new Dictionary<string, object>
		{
			{ "r", variable.r },
			{ "g", variable.g },
			{ "b", variable.b },
			{ "a", variable.a }
		};
	}

	public static Dictionary<string, object> ToGDEDict(this Color variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.Color.ToString()
			},
			{
				fieldName,
				variable.ToDictValue()
			}
		};
	}

	public static object ToDictValue<T>(this T variable) where T : IGDEData
	{
		string result = string.Empty;
		if (variable != null)
		{
			result = variable.Key;
		}
		return result;
	}

	public static Dictionary<string, object> ToGDEDict<T>(this T variable, string fieldName) where T : IGDEData
	{
		return new Dictionary<string, object>
		{
			{
				fieldName,
				variable.ToDictValue()
			},
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				variable.SchemaName()
			}
		};
	}

	public static Dictionary<string, object> ToGDEDict(this GameObject variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.GameObject.ToString()
			},
			{
				fieldName,
				variable.GetPath()
			}
		};
	}

	public static Dictionary<string, object> ToGDEDict(this Texture2D variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.Texture2D.ToString()
			},
			{
				fieldName,
				variable.GetPath()
			}
		};
	}

	public static Dictionary<string, object> ToGDEDict(this Material variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.Material.ToString()
			},
			{
				fieldName,
				variable.GetPath()
			}
		};
	}

	public static Dictionary<string, object> ToGDEDict(this AudioClip variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.AudioClip.ToString()
			},
			{
				fieldName,
				variable.GetPath()
			}
		};
	}

	public static Dictionary<string, object> ToGDEDict(this Sprite variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.Sprite.ToString()
			},
			{
				fieldName,
				variable.GetPath()
			}
		};
	}

	public static Dictionary<string, object> ToGDEDict(this List<bool> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.Bool.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 1);
		List<object> list = new List<object>();
		if (variable != null)
		{
			for (int i = 0; i < variable.Count; i++)
			{
				list.Add(variable[i].ToDictValue());
			}
		}
		dictionary.Add(fieldName, list);
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<int> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.Int.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 1);
		List<object> list = new List<object>();
		if (variable != null)
		{
			for (int i = 0; i < variable.Count; i++)
			{
				list.Add(variable[i].ToDictValue());
			}
		}
		dictionary.Add(fieldName, list);
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<float> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.Float.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 1);
		List<object> list = new List<object>();
		if (variable != null)
		{
			for (int i = 0; i < variable.Count; i++)
			{
				list.Add(variable[i].ToDictValue());
			}
		}
		dictionary.Add(fieldName, list);
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<string> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.String.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 1);
		List<object> list = new List<object>();
		if (variable != null)
		{
			for (int i = 0; i < variable.Count; i++)
			{
				list.Add(variable[i].ToDictValue());
			}
		}
		dictionary.Add(fieldName, list);
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<Vector2> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.Vector2.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 1);
		List<object> list = new List<object>();
		if (variable != null)
		{
			for (int i = 0; i < variable.Count; i++)
			{
				list.Add(variable[i].ToDictValue());
			}
		}
		dictionary.Add(fieldName, list);
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<Vector3> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.Vector3.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 1);
		List<object> list = new List<object>();
		if (variable != null)
		{
			for (int i = 0; i < variable.Count; i++)
			{
				list.Add(variable[i].ToDictValue());
			}
		}
		dictionary.Add(fieldName, list);
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<Vector4> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.Vector4.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 1);
		List<object> list = new List<object>();
		if (variable != null)
		{
			for (int i = 0; i < variable.Count; i++)
			{
				list.Add(variable[i].ToDictValue());
			}
		}
		dictionary.Add(fieldName, list);
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<Color> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.Color.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 1);
		List<object> list = new List<object>();
		if (variable != null)
		{
			for (int i = 0; i < variable.Count; i++)
			{
				list.Add(variable[i].ToDictValue());
			}
		}
		dictionary.Add(fieldName, list);
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict<T>(this List<T> variable, string fieldName) where T : IGDEData
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				variable.SchemaName()
			},
			{
				string.Format("{0}{1}", "_gdeIsList_", fieldName),
				1
			},
			{
				fieldName,
				variable.GetKeyList()
			}
		};
	}

	public static Dictionary<string, object> ToGDEDict(this List<GameObject> variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.GameObject.ToString()
			},
			{
				string.Format("{0}{1}", "_gdeIsList_", fieldName),
				1
			},
			{
				fieldName,
				variable.GetPathList()
			}
		};
	}

	public static Dictionary<string, object> ToGDEDict(this List<Texture2D> variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.Texture2D.ToString()
			},
			{
				string.Format("{0}{1}", "_gdeIsList_", fieldName),
				1
			},
			{
				fieldName,
				variable.GetPathList()
			}
		};
	}

	public static Dictionary<string, object> ToGDEDict(this List<Material> variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.Material.ToString()
			},
			{
				string.Format("{0}{1}", "_gdeIsList_", fieldName),
				1
			},
			{
				fieldName,
				variable.GetPathList()
			}
		};
	}

	public static Dictionary<string, object> ToGDEDict(this List<AudioClip> variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.AudioClip.ToString()
			},
			{
				string.Format("{0}{1}", "_gdeIsList_", fieldName),
				1
			},
			{
				fieldName,
				variable.GetPathList()
			}
		};
	}

	public static Dictionary<string, object> ToGDEDict(this List<Sprite> variable, string fieldName)
	{
		return new Dictionary<string, object>
		{
			{
				string.Format("{0}{1}", "_gdeType_", fieldName),
				BasicFieldType.Sprite.ToString()
			},
			{
				string.Format("{0}{1}", "_gdeIsList_", fieldName),
				1
			},
			{
				fieldName,
				variable.GetPathList()
			}
		};
	}

	public static Dictionary<string, object> ToGDEDict(this List<List<bool>> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.Bool.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 2);
		List<List<object>> list = new List<List<object>>();
		if (variable != null)
		{
			foreach (List<bool> item in variable)
			{
				List<object> list2 = new List<object>();
				if (item != null)
				{
					foreach (bool item2 in item)
					{
						list2.Add(item2.ToDictValue());
					}
				}
				list.Add(list2);
			}
		}
		dictionary.Add(fieldName, list);
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<List<int>> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.Int.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 2);
		List<List<object>> list = new List<List<object>>();
		if (variable != null)
		{
			foreach (List<int> item in variable)
			{
				List<object> list2 = new List<object>();
				if (item != null)
				{
					foreach (int item2 in item)
					{
						list2.Add(item2.ToDictValue());
					}
				}
				list.Add(list2);
			}
		}
		dictionary.Add(fieldName, list);
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<List<float>> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.Float.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 2);
		List<List<object>> list = new List<List<object>>();
		if (variable != null)
		{
			foreach (List<float> item in variable)
			{
				List<object> list2 = new List<object>();
				if (item != null)
				{
					foreach (float item2 in item)
					{
						list2.Add(item2.ToDictValue());
					}
				}
				list.Add(list2);
			}
		}
		dictionary.Add(fieldName, list);
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<List<string>> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.String.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 2);
		List<List<object>> list = new List<List<object>>();
		if (variable != null)
		{
			foreach (List<string> item in variable)
			{
				List<object> list2 = new List<object>();
				if (item != null)
				{
					foreach (string item2 in item)
					{
						list2.Add(item2.ToDictValue());
					}
				}
				list.Add(list2);
			}
		}
		dictionary.Add(fieldName, list);
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<List<Vector2>> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.Vector2.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 2);
		List<List<object>> list = new List<List<object>>();
		if (variable != null)
		{
			foreach (List<Vector2> item in variable)
			{
				List<object> list2 = new List<object>();
				if (item != null)
				{
					foreach (Vector2 item2 in item)
					{
						list2.Add(item2.ToDictValue());
					}
				}
				list.Add(list2);
			}
		}
		dictionary.Add(fieldName, list);
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<List<Vector3>> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.Vector3.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 2);
		List<List<object>> list = new List<List<object>>();
		if (variable != null)
		{
			foreach (List<Vector3> item in variable)
			{
				List<object> list2 = new List<object>();
				if (item != null)
				{
					foreach (Vector3 item2 in item)
					{
						list2.Add(item2.ToDictValue());
					}
				}
				list.Add(list2);
			}
		}
		dictionary.Add(fieldName, list);
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<List<Vector4>> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.Vector4.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 2);
		List<List<object>> list = new List<List<object>>();
		if (variable != null)
		{
			foreach (List<Vector4> item in variable)
			{
				List<object> list2 = new List<object>();
				if (item != null)
				{
					foreach (Vector4 item2 in item)
					{
						list2.Add(item2.ToDictValue());
					}
				}
				list.Add(list2);
			}
		}
		dictionary.Add(fieldName, list);
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<List<Color>> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.Color.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 2);
		List<List<object>> list = new List<List<object>>();
		if (variable != null)
		{
			foreach (List<Color> item in variable)
			{
				List<object> list2 = new List<object>();
				if (item != null)
				{
					foreach (Color item2 in item)
					{
						list2.Add(item2.ToDictValue());
					}
				}
				list.Add(list2);
			}
		}
		dictionary.Add(fieldName, list);
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict<T>(this List<List<T>> variable, string fieldName) where T : IGDEData
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), variable.SchemaName());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 2);
		if (variable != null)
		{
			dictionary.Add(fieldName, variable.GetKeyList());
		}
		else
		{
			dictionary.Add(fieldName, new List<List<object>>());
		}
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<List<GameObject>> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.GameObject.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 2);
		if (variable != null)
		{
			dictionary.Add(fieldName, variable.GetPathList());
		}
		else
		{
			dictionary.Add(fieldName, new List<List<object>>());
		}
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<List<Texture2D>> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.Texture2D.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 2);
		if (variable != null)
		{
			dictionary.Add(fieldName, variable.GetPathList());
		}
		else
		{
			dictionary.Add(fieldName, new List<List<object>>());
		}
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<List<Material>> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.Material.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 2);
		if (variable != null)
		{
			dictionary.Add(fieldName, variable.GetPathList());
		}
		else
		{
			dictionary.Add(fieldName, new List<List<object>>());
		}
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<List<Sprite>> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.Sprite.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 2);
		if (variable != null)
		{
			dictionary.Add(fieldName, variable.GetPathList());
		}
		else
		{
			dictionary.Add(fieldName, new List<List<object>>());
		}
		return dictionary;
	}

	public static Dictionary<string, object> ToGDEDict(this List<List<AudioClip>> variable, string fieldName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add(string.Format("{0}{1}", "_gdeType_", fieldName), BasicFieldType.AudioClip.ToString());
		dictionary.Add(string.Format("{0}{1}", "_gdeIsList_", fieldName), 2);
		if (variable != null)
		{
			dictionary.Add(fieldName, variable.GetPathList());
		}
		else
		{
			dictionary.Add(fieldName, new List<List<object>>());
		}
		return dictionary;
	}
}
