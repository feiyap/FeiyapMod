using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace GameDataEditor;

public static class ListExtensions
{
	public static MethodInfo DeepCopyMethodInfo = typeof(ListExtensions).GetMethod("DeepCopy");

	public static object GetPath<T>(this T variable) where T : UnityEngine.Object
	{
		return string.Empty;
	}

	public static List<object> GetKeyList<T>(this List<T> variable) where T : IGDEData
	{
		List<object> list = new List<object>();
		if (variable != null)
		{
			foreach (T item in variable)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public static List<object> GetPathList<T>(this List<T> variable) where T : UnityEngine.Object
	{
		List<object> list = new List<object>();
		if (variable != null)
		{
			foreach (T item in variable)
			{
				list.Add(item.GetPath());
			}
		}
		return list;
	}

	public static List<List<object>> GetKeyList<T>(this List<List<T>> variable) where T : IGDEData
	{
		List<List<object>> list = new List<List<object>>();
		foreach (List<T> item in variable)
		{
			List<object> keyList = item.GetKeyList();
			list.Add(keyList);
		}
		return list;
	}

	public static List<List<object>> GetPathList<T>(this List<List<T>> variable) where T : UnityEngine.Object
	{
		List<List<object>> list = new List<List<object>>();
		foreach (List<T> item in variable)
		{
			List<object> pathList = item.GetPathList();
			list.Add(pathList);
		}
		return list;
	}

	public static bool IsValidIndex<T>(this List<T> variable, int index)
	{
		if (index > -1 && variable != null)
		{
			return index < variable.Count;
		}
		return false;
	}

	public static List<T> DeepCopy<T>(this List<T> variable)
	{
		List<T> list = new List<T>();
		T val = default(T);
		foreach (T item in variable)
		{
			if (item == null)
			{
				val = item;
			}
			else if (item.IsCloneableType())
			{
				val = (T)((ICloneable)(object)item).Clone();
			}
			else if (item.IsGenericList())
			{
				Type type = item.GetType().GetGenericArguments()[0];
				val = (T)DeepCopyMethodInfo.MakeGenericMethod(type).Invoke(item, new object[1] { item });
			}
			else if (item.IsGenericDictionary())
			{
				Type[] genericArguments = item.GetType().GetGenericArguments();
				Type type2 = genericArguments[0];
				Type type3 = genericArguments[1];
				val = (T)DictionaryExtensions.DeepCopyMethodInfo.MakeGenericMethod(type2, type3).Invoke(item, new object[1] { item });
			}
			else
			{
				val = item;
			}
			list.Add(val);
		}
		return list;
	}

	public static List<int> AllIndexesOf<T>(this List<T> variable, T searchValue)
	{
		List<int> list = new List<int>();
		int num;
		for (num = 0; num <= variable.Count; num++)
		{
			num = variable.IndexOf(searchValue, num);
			if (num == -1)
			{
				break;
			}
			list.Add(num);
		}
		return list;
	}

	public static T Random<T>(this List<T> variable)
	{
		T result = default(T);
		if (variable != null)
		{
			int index = UnityEngine.Random.Range(0, variable.Count);
			if (variable.IsValidIndex(index))
			{
				return variable[index];
			}
		}
		return result;
	}

	public static List<T> Random<T>(this List<T> variable, int Num)
	{
		List<T> list = new List<T>();
		List<T> list2 = new List<T>();
		list2.AddRange(variable);
		if (variable != null)
		{
			for (int i = 0; i < Num; i++)
			{
				if (list2.Count >= 1)
				{
					T item = list2.Random();
					list2.Remove(item);
					list.Add(item);
				}
			}
		}
		return list;
	}

	public static T Random<T>(this List<T> variable, List<T> Except)
	{
		T result = default(T);
		List<T> list = new List<T>();
		if (variable != null)
		{
			list.AddRange(variable);
			if (Except != null)
			{
				foreach (T item in Except)
				{
					list.Remove(item);
				}
			}
		}
		if (list.Count >= 1)
		{
			int index = UnityEngine.Random.Range(0, list.Count);
			if (list.IsValidIndex(index))
			{
				return list[index];
			}
		}
		return result;
	}

	public static void InsertRandom<T>(this List<T> variable, T Input)
	{
		if (variable != null)
		{
			int index = UnityEngine.Random.Range(0, variable.Count);
			variable.Insert(index, Input);
		}
	}

	public static void Enqueue<T>(this List<T> variable, T Input)
	{
		variable.Add(Input);
	}

	public static T Dequeue<T>(this List<T> variable)
	{
		if (variable.Count == 0)
		{
			return default(T);
		}
		T result = variable[0];
		variable.RemoveAt(0);
		return result;
	}
}
