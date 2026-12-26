using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace GameDataEditor;

public static class DictionaryExtensions
{
	public static StringBuilder _TempSb = new StringBuilder();

	public static MethodInfo DeepCopyMethodInfo = typeof(DictionaryExtensions).GetMethod("DeepCopy");

	public static bool Merge<TKey, TValue>(this Dictionary<TKey, TValue> variable, bool override_existing, params Dictionary<TKey, TValue>[] others)
	{
		bool result = true;
		try
		{
			for (int i = 0; i < others.Length; i++)
			{
				foreach (KeyValuePair<TKey, TValue> item in others[i])
				{
					if (override_existing)
					{
						variable.TryAddOrUpdateValue(item.Key, item.Value);
					}
					else if (!variable.ContainsKey(item.Key))
					{
						variable.Add(item.Key, item.Value);
					}
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryAddOrUpdateValue<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, TValue value)
	{
		try
		{
			if (variable.ContainsKey(key))
			{
				variable[key] = value;
				return true;
			}
			return variable.TryAddValue(key, value);
		}
		catch
		{
			return false;
		}
	}

	public static bool TryAddValue<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, TValue value)
	{
		try
		{
			variable.Add(key, value);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static bool TryGetList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<object> value)
	{
		bool result = true;
		value = null;
		try
		{
			variable.TryGetValue(key, out var value2);
			value = value2 as List<object>;
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetTwoDList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<List<object>> value)
	{
		bool result = true;
		value = null;
		try
		{
			value = new List<List<object>>();
			if (variable.TryGetList(key, out var value2))
			{
				value = value2.ConvertAll((object obj2) => obj2 as List<object>);
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetBool<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out bool value, string MainValue = "")
	{
		bool result = true;
		value = false;
		try
		{
			variable.TryGetValue(key, out var value2);
			value = Convert.ToBoolean(value2);
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetBoolList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<bool> value)
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetList(key, out var value2))
			{
				value = value2.ConvertAll((object value3) => Convert.ToBoolean(value3));
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetBoolTwoDList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<List<bool>> value)
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetList(key, out var value2))
			{
				value = new List<List<bool>>();
				foreach (object item2 in value2)
				{
					List<bool> item = (item2 as List<object>).ConvertAll((object value3) => Convert.ToBoolean(value3));
					value.Add(item);
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetString<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out string value, string Mainkey = "")
	{
		bool flag = true;
		value = "";
		try
		{
			flag = variable.TryGetValue(key, out var value2);
			if (flag)
			{
				_TempSb = new StringBuilder();
				value = value2.ToString();
			}
		}
		catch
		{
			flag = false;
		}
		return flag;
	}

	public static bool TryGetStringList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<string> value, string MainKey = "")
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetList(key, out var value2) && value2 != null)
			{
				value = value2.ConvertAll((object obj2) => obj2.ToString());
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetStringTwoDList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<List<string>> value)
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetList(key, out var value2))
			{
				value = new List<List<string>>();
				foreach (object item2 in value2)
				{
					List<string> item = (item2 as List<object>).ConvertAll((object obj2) => obj2.ToString());
					value.Add(item);
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetFloat<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out float value, string Mainvalue = "")
	{
		bool result = true;
		value = 0f;
		try
		{
			variable.TryGetValue(key, out var value2);
			value = float.Parse(value2.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture);
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetFloatList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<float> value)
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetList(key, out var value2))
			{
				value = value2.ConvertAll((object obj2) => float.Parse(obj2.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture));
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetFloatTwoDList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<List<float>> value)
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetList(key, out var value2))
			{
				value = new List<List<float>>();
				foreach (object item2 in value2)
				{
					List<float> item = (item2 as List<object>).ConvertAll((object obj2) => float.Parse(obj2.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture));
					value.Add(item);
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetInt<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out int value, string MainKey = "")
	{
		bool result = true;
		value = 0;
		try
		{
			variable.TryGetValue(key, out var value2);
			value = Convert.ToInt32(value2);
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetIntList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<int> value, string MainKey = "")
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetList(key, out var value2))
			{
				value = value2.ConvertAll((object value3) => Convert.ToInt32(value3));
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetIntTwoDList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<List<int>> value)
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetList(key, out var value2))
			{
				value = new List<List<int>>();
				foreach (object item2 in value2)
				{
					List<int> item = (item2 as List<object>).ConvertAll((object value3) => Convert.ToInt32(value3));
					value.Add(item);
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetVector2<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out Vector2 value, string MainKey = "")
	{
		bool result = true;
		value = Vector2.zero;
		try
		{
			variable.TryGetValue(key, out var value2);
			if (value2 is Dictionary<string, object> dictionary)
			{
				value.x = float.Parse(dictionary["x"].ToString(), NumberStyles.Float, CultureInfo.InvariantCulture);
				value.y = float.Parse(dictionary["y"].ToString(), NumberStyles.Float, CultureInfo.InvariantCulture);
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetVector2List<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<Vector2> value)
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetList(key, out var value2))
			{
				value = new List<Vector2>();
				foreach (object item2 in value2)
				{
					Dictionary<string, object> dictionary = item2 as Dictionary<string, object>;
					Vector2 item = default(Vector2);
					if (dictionary != null)
					{
						dictionary.TryGetFloat("x", out item.x);
						dictionary.TryGetFloat("y", out item.y);
					}
					value.Add(item);
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetVector2TwoDList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<List<Vector2>> value)
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetTwoDList(key, out var value2))
			{
				value = new List<List<Vector2>>();
				foreach (List<object> item2 in value2)
				{
					List<object> obj = item2 as List<object>;
					List<Vector2> list = new List<Vector2>();
					foreach (object item3 in obj)
					{
						Dictionary<string, object> dictionary = item3 as Dictionary<string, object>;
						Vector2 item = default(Vector2);
						if (dictionary != null)
						{
							dictionary.TryGetFloat("x", out item.x);
							dictionary.TryGetFloat("y", out item.y);
						}
						list.Add(item);
					}
					value.Add(list);
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetVector3<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out Vector3 value, string MainKey = "")
	{
		bool result = true;
		value = Vector3.zero;
		try
		{
			variable.TryGetValue(key, out var value2);
			if (value2 is Dictionary<string, object> dictionary)
			{
				value.x = float.Parse(dictionary["x"].ToString(), NumberStyles.Float, CultureInfo.InvariantCulture);
				value.y = float.Parse(dictionary["y"].ToString(), NumberStyles.Float, CultureInfo.InvariantCulture);
				value.z = float.Parse(dictionary["z"].ToString(), NumberStyles.Float, CultureInfo.InvariantCulture);
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetVector3List<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<Vector3> value, string MainKey = "")
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetList(key, out var value2))
			{
				value = new List<Vector3>();
				foreach (object item2 in value2)
				{
					Dictionary<string, object> dictionary = item2 as Dictionary<string, object>;
					Vector3 item = default(Vector3);
					if (dictionary != null)
					{
						dictionary.TryGetFloat("x", out item.x);
						dictionary.TryGetFloat("y", out item.y);
						dictionary.TryGetFloat("z", out item.z);
					}
					value.Add(item);
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetVector3TwoDList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<List<Vector3>> value)
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetTwoDList(key, out var value2))
			{
				value = new List<List<Vector3>>();
				foreach (List<object> item2 in value2)
				{
					List<object> obj = item2 as List<object>;
					List<Vector3> list = new List<Vector3>();
					foreach (object item3 in obj)
					{
						Dictionary<string, object> dictionary = item3 as Dictionary<string, object>;
						Vector3 item = default(Vector3);
						if (dictionary != null)
						{
							dictionary.TryGetFloat("x", out item.x);
							dictionary.TryGetFloat("y", out item.y);
							dictionary.TryGetFloat("z", out item.z);
						}
						list.Add(item);
					}
					value.Add(list);
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetVector4<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out Vector4 value)
	{
		bool result = true;
		value = Vector4.zero;
		try
		{
			variable.TryGetValue(key, out var value2);
			if (value2 is Dictionary<string, object> dictionary)
			{
				value.x = Convert.ToSingle(dictionary["x"]);
				value.y = Convert.ToSingle(dictionary["y"]);
				value.z = Convert.ToSingle(dictionary["z"]);
				value.w = Convert.ToSingle(dictionary["w"]);
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetVector4List<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<Vector4> value)
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetList(key, out var value2))
			{
				value = new List<Vector4>();
				foreach (object item2 in value2)
				{
					Dictionary<string, object> dictionary = item2 as Dictionary<string, object>;
					Vector4 item = default(Vector4);
					if (dictionary != null)
					{
						dictionary.TryGetFloat("x", out item.x);
						dictionary.TryGetFloat("y", out item.y);
						dictionary.TryGetFloat("z", out item.z);
						dictionary.TryGetFloat("w", out item.w);
					}
					value.Add(item);
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetVector4TwoDList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<List<Vector4>> value)
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetTwoDList(key, out var value2))
			{
				value = new List<List<Vector4>>();
				foreach (List<object> item2 in value2)
				{
					List<object> obj = item2 as List<object>;
					List<Vector4> list = new List<Vector4>();
					foreach (object item3 in obj)
					{
						Dictionary<string, object> dictionary = item3 as Dictionary<string, object>;
						Vector4 item = default(Vector4);
						if (dictionary != null)
						{
							dictionary.TryGetFloat("x", out item.x);
							dictionary.TryGetFloat("y", out item.y);
							dictionary.TryGetFloat("z", out item.z);
							dictionary.TryGetFloat("w", out item.w);
						}
						list.Add(item);
					}
					value.Add(list);
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetColor<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out Color value)
	{
		bool result = true;
		value = Color.black;
		try
		{
			variable.TryGetValue(key, out var value2);
			if (value2 is Dictionary<string, object> variable2)
			{
				variable2.TryGetFloat("r", out value.r);
				variable2.TryGetFloat("g", out value.g);
				variable2.TryGetFloat("b", out value.b);
				variable2.TryGetFloat("a", out value.a);
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetColorList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<Color> value)
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetList(key, out var value2))
			{
				value = new List<Color>();
				foreach (object item2 in value2)
				{
					Dictionary<string, object> dictionary = item2 as Dictionary<string, object>;
					Color item = default(Color);
					if (dictionary != null)
					{
						dictionary.TryGetFloat("r", out item.r);
						dictionary.TryGetFloat("g", out item.g);
						dictionary.TryGetFloat("b", out item.b);
						dictionary.TryGetFloat("a", out item.a);
					}
					value.Add(item);
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetColorTwoDList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<List<Color>> value)
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetTwoDList(key, out var value2))
			{
				value = new List<List<Color>>();
				foreach (List<object> item2 in value2)
				{
					List<object> obj = item2 as List<object>;
					List<Color> list = new List<Color>();
					foreach (object item3 in obj)
					{
						Dictionary<string, object> dictionary = item3 as Dictionary<string, object>;
						Color item = default(Vector4);
						if (dictionary != null)
						{
							dictionary.TryGetFloat("r", out item.r);
							dictionary.TryGetFloat("g", out item.g);
							dictionary.TryGetFloat("b", out item.b);
							dictionary.TryGetFloat("a", out item.a);
						}
						list.Add(item);
					}
					value.Add(list);
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetUnityType<TValue, T>(this Dictionary<string, TValue> variable, string key, out T value, string MainKey) where T : UnityEngine.Object
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetString(key, out var value2))
			{
				if (variable.TryGetString("_gdeSchema", out var _))
				{
					if (typeof(Sprite).IsAssignableFrom(typeof(T)) || typeof(Texture2D).IsAssignableFrom(typeof(T)) || typeof(GameObject).IsAssignableFrom(typeof(T)))
					{
						value = AddressableLoadManager.LoadAddressableAsset<T>(value2);
					}
					else
					{
						value = Resources.Load<T>(value2);
					}
				}
				else
				{
					value = Resources.Load<T>(value2);
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetUnityTypeList<TKey, TValue, T>(this Dictionary<TKey, TValue> variable, TKey key, out List<T> value) where T : UnityEngine.Object
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetStringList(key, out var value2))
			{
				value = new List<T>();
				foreach (string item in value2)
				{
					if (typeof(Sprite).IsAssignableFrom(typeof(T)) || typeof(Texture2D).IsAssignableFrom(typeof(T)) || typeof(GameObject).IsAssignableFrom(typeof(T)))
					{
						value.Add(AddressableLoadManager.LoadAddressableAsset<T>(item));
					}
					else
					{
						value.Add(Resources.Load<T>(item));
					}
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetUnityTypeTwoDList<TKey, TValue, T>(this Dictionary<TKey, TValue> variable, TKey key, out List<List<T>> value) where T : UnityEngine.Object
	{
		bool result = true;
		value = null;
		try
		{
			if (variable.TryGetStringTwoDList(key, out var value2))
			{
				value = new List<List<T>>();
				foreach (List<string> item in value2)
				{
					List<T> list = new List<T>();
					foreach (string item2 in item)
					{
						list.Add(Resources.Load<T>(item2));
					}
					value.Add(list);
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetGameObject<TValue>(this Dictionary<string, TValue> variable, string key, out GameObject value, string MainKey = "")
	{
		return variable.TryGetUnityType<TValue, GameObject>(key, out value, MainKey);
	}

	public static bool TryGetGameObjectList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<GameObject> value, string MainKey = "")
	{
		try
		{
			return variable.TryGetUnityTypeList(key, out value);
		}
		catch
		{
			value = null;
			return false;
		}
	}

	public static bool TryGetGameObjectTwoDList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<List<GameObject>> value, string MainKey = "")
	{
		return variable.TryGetUnityTypeTwoDList(key, out value);
	}

	public static bool TryGetTexture2D<TValue>(this Dictionary<string, TValue> variable, string key, out Texture2D value, string MainKey = "")
	{
		return variable.TryGetUnityType<TValue, Texture2D>(key, out value, MainKey);
	}

	public static bool TryGetTexture2DList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<Texture2D> value, string MainKey = "")
	{
		return variable.TryGetUnityTypeList(key, out value);
	}

	public static bool TryGetTexture2DTwoDList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<List<Texture2D>> value, string MainKey = "")
	{
		return variable.TryGetUnityTypeTwoDList(key, out value);
	}

	public static bool TryGetMaterial<TValue>(this Dictionary<string, TValue> variable, string key, out Material value, string MainKey = "")
	{
		return variable.TryGetUnityType<TValue, Material>(key, out value, MainKey);
	}

	public static bool TryGetMaterialList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<Material> value, string MainKey = "")
	{
		return variable.TryGetUnityTypeList(key, out value);
	}

	public static bool TryGetMaterialTwoDList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<List<Material>> value, string MainKey = "")
	{
		return variable.TryGetUnityTypeTwoDList(key, out value);
	}

	public static bool TryGetAudioClip<TValue>(this Dictionary<string, TValue> variable, string key, out AudioClip value, string MainKey = "")
	{
		return variable.TryGetUnityType<TValue, AudioClip>(key, out value, MainKey);
	}

	public static bool TryGetSprite<TValue>(this Dictionary<string, TValue> variable, string key, out Sprite value, string MainKey = "")
	{
		return variable.TryGetUnityType<TValue, Sprite>(key, out value, MainKey);
	}

	public static bool TryGetSpriteList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<Sprite> value, string MainKey = "")
	{
		return variable.TryGetUnityTypeList(key, out value);
	}

	public static bool TryGetSpriteTwoDList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<List<Sprite>> value, string MainKey = "")
	{
		return variable.TryGetUnityTypeTwoDList(key, out value);
	}

	public static bool TryGetAudioClipList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<AudioClip> value, string MainKey = "")
	{
		return variable.TryGetUnityTypeList(key, out value);
	}

	public static bool TryGetAudioClipTwoDList<TKey, TValue>(this Dictionary<TKey, TValue> variable, TKey key, out List<List<AudioClip>> value, string MainKey = "")
	{
		return variable.TryGetUnityTypeTwoDList(key, out value);
	}

	[Obsolete("This method is obsolete. To load a Custom type, call its constructor and pass the item key: var item = new GDEExampleData(my_key); If this warning is from a Generated GDE Data Class, Regenerate your data classes to fix this warning.")]
	public static bool TryGetCustom<TKey, TValue, T>(this Dictionary<TKey, TValue> variable, TKey key, out T value) where T : IGDEData
	{
		bool result = true;
		value = null;
		try
		{
			value = (T)Activator.CreateInstance(typeof(T), key.ToString());
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetCustomList<TKey, TValue, T>(this Dictionary<TKey, TValue> variable, TKey key, out List<T> value) where T : IGDEData
	{
		bool result = true;
		value = new List<T>();
		try
		{
			if (variable.TryGetStringList(key, out var value2))
			{
				for (int i = 0; i < value2.Count; i++)
				{
					value.Add((T)Activator.CreateInstance(typeof(T), value2[i]));
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static bool TryGetCustomTwoDList<TKey, TValue, T>(this Dictionary<TKey, TValue> variable, TKey key, out List<List<T>> value) where T : IGDEData
	{
		bool result = true;
		value = new List<List<T>>();
		try
		{
			if (variable.TryGetStringTwoDList(key, out var value2))
			{
				foreach (List<string> item in value2)
				{
					List<T> list = new List<T>();
					if (item != null)
					{
						for (int i = 0; i < item.Count; i++)
						{
							list.Add((T)Activator.CreateInstance(typeof(T), item[i]));
						}
						value.Add(list);
					}
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static Dictionary<TKey, TValue> DeepCopy<TKey, TValue>(this Dictionary<TKey, TValue> variable)
	{
		Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();
		TKey val = default(TKey);
		TValue val2 = default(TValue);
		foreach (KeyValuePair<TKey, TValue> item in variable)
		{
			if (item.Key == null)
			{
				val = item.Key;
			}
			else if (item.Key.IsCloneableType())
			{
				val = (TKey)((ICloneable)(object)item.Key).Clone();
			}
			else if (item.Key.IsGenericList())
			{
				Type type = item.Key.GetType().GetGenericArguments()[0];
				val = (TKey)ListExtensions.DeepCopyMethodInfo.MakeGenericMethod(type).Invoke(item.Key, new object[1] { item.Key });
			}
			else if (item.Key.IsGenericDictionary())
			{
				Type[] genericArguments = item.Key.GetType().GetGenericArguments();
				Type type2 = genericArguments[0];
				Type type3 = genericArguments[1];
				val = (TKey)DeepCopyMethodInfo.MakeGenericMethod(type2, type3).Invoke(item.Key, new object[1] { item.Key });
			}
			else
			{
				val = item.Key;
			}
			if (item.Value == null)
			{
				val2 = item.Value;
			}
			else if (item.Value.IsCloneableType())
			{
				val2 = (TValue)((ICloneable)(object)item.Value).Clone();
			}
			else if (item.Value.IsGenericList())
			{
				Type type4 = item.Value.GetType().GetGenericArguments()[0];
				val2 = (TValue)ListExtensions.DeepCopyMethodInfo.MakeGenericMethod(type4).Invoke(item.Value, new object[1] { item.Value });
			}
			else if (item.Value.IsGenericDictionary())
			{
				Type[] genericArguments2 = item.Value.GetType().GetGenericArguments();
				Type type5 = genericArguments2[0];
				Type type6 = genericArguments2[1];
				val2 = (TValue)DeepCopyMethodInfo.MakeGenericMethod(type5, type6).Invoke(item.Value, new object[1] { item.Value });
			}
			else
			{
				val2 = item.Value;
			}
			dictionary.Add(val, val2);
		}
		return dictionary;
	}

	public static bool Merge<TKey, TValue>(this Dictionary<TKey, TValue> variable, params Dictionary<TKey, TValue>[] others)
	{
		bool result = true;
		try
		{
			for (int i = 0; i < others.Length; i++)
			{
				foreach (KeyValuePair<TKey, TValue> item in others[i])
				{
					variable.TryAddOrUpdateValue(item.Key, item.Value);
				}
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}
}
