using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameDataEditor;

public static class GenericExtensions
{
	public static bool IsCloneableType<T>(this T variable)
	{
		return typeof(ICloneable).IsAssignableFrom(variable.GetType());
	}

	public static bool IsGenericList<T>(this T variable)
	{
		Type[] interfaces = variable.GetType().GetInterfaces();
		foreach (Type type in interfaces)
		{
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IList<>))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsGenericDictionary<T>(this T variable)
	{
		Type[] interfaces = variable.GetType().GetInterfaces();
		foreach (Type type in interfaces)
		{
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IDictionary<, >))
			{
				return true;
			}
		}
		return false;
	}

	public static bool DerivesFromUnityObject<T>(this T variable)
	{
		return typeof(UnityEngine.Object).IsAssignableFrom(variable.GetType());
	}

	public static T DeepCopyCollection<T>(this T variable)
	{
		if (variable == null)
		{
			return variable;
		}
		T result = variable;
		if (variable.IsGenericDictionary())
		{
			Type[] genericArguments = variable.GetType().GetGenericArguments();
			Type type = genericArguments[0];
			Type type2 = genericArguments[1];
			result = (T)DictionaryExtensions.DeepCopyMethodInfo.MakeGenericMethod(type, type2).Invoke(variable, new object[1] { variable });
		}
		else if (variable.IsGenericList())
		{
			Type type3 = variable.GetType().GetGenericArguments()[0];
			result = (T)ListExtensions.DeepCopyMethodInfo.MakeGenericMethod(type3).Invoke(variable, new object[1] { variable });
		}
		return result;
	}
}
