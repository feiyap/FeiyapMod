using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;

namespace ChronoArkMod;

public static class Extensions
{
	public static readonly Regex InvalidFileNameCharRegex = new Regex("[><?？*|\\\"~\\\\!$%^&+{};:',.·`！￥…、【】：；‘’“”《》，。=]");

	public static bool IsNullOrEmpty(this string str)
	{
		return string.IsNullOrEmpty(str);
	}

	public static void ForEach<T>(this T[] array, Func<int, T, bool> _action)
	{
		int i = 0;
		for (int num = array.Length; i < num && !_action(i, array[i]); i++)
		{
		}
	}

	public static bool TryGetFromKeyField(this Dictionary<string, object> dictionary, string key, string field, out object value)
	{
		value = null;
		try
		{
			if (dictionary.ContainsKey(key))
			{
				object obj = dictionary[key];
				if (obj is Dictionary<string, object> && (obj as Dictionary<string, object>).ContainsKey(field))
				{
					return (obj as Dictionary<string, object>).TryGetValue(field, out value);
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public static string PathFix(this string path)
	{
		return path.Replace('\\', '/');
	}

	public static bool HasInvalidCharForFileName(this string fileName)
	{
		return InvalidFileNameCharRegex.IsMatch(fileName);
	}

	public static T[] ChangeArrType<TA, T>(this TA[] arrSrc, Func<TA, T> changeFunc = null)
	{
		T[] array = new T[arrSrc.Length];
		int i = 0;
		for (int num = arrSrc.Length; i < num; i++)
		{
			if (changeFunc != null)
			{
				array[i] = changeFunc(arrSrc[i]);
			}
			else
			{
				array[i] = (T)Convert.ChangeType(arrSrc[i], typeof(T));
			}
		}
		return array;
	}

	public static object GetSingleton(this Type type)
	{
		return typeof(Singleton<>).MakeGenericType(type).GetProperty("Instance").GetValue(null);
	}

	public static T GetSingletonAs<T>(this Type type)
	{
		return (T)type.GetSingleton();
	}

	public static void DestorySingleton(this Type type)
	{
		typeof(Singleton<>).MakeGenericType(type).GetMethod("Destory").Invoke(null, null);
	}

	public static IEnumerable<ModDefinition.CustomGDEAttribute> GetCustomGDEAttributes(this MemberInfo memberInfo)
	{
		Attribute[] customAttributes = Attribute.GetCustomAttributes(memberInfo, typeof(ModDefinition.CustomGDEAttribute));
		for (int i = 0; i < customAttributes.Length; i++)
		{
			if (customAttributes[i] is ModDefinition.CustomGDEAttribute customGDEAttribute && !string.IsNullOrEmpty(customGDEAttribute.TargetKey) && !string.IsNullOrEmpty(customGDEAttribute.TargetField))
			{
				yield return customGDEAttribute;
			}
		}
	}
}
