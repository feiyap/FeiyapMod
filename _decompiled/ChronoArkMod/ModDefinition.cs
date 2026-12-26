using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ChronoArkMod.ModData;

namespace ChronoArkMod;

public abstract class ModDefinition
{
	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true)]
	public class CustomGDEAttribute : Attribute
	{
		public string TargetKey { get; set; }

		public string TargetField { get; set; }

		public Type ModItemKeysType { get; set; }

		public CustomGDEAttribute(string targetKey, string targetField)
		{
			TargetKey = targetKey;
			TargetField = targetField;
		}

		public CustomGDEAttribute(Type CustomKeyType, string targetKey, string targetField)
		{
			TargetKey = targetKey;
			TargetField = targetField;
			ModItemKeysType = CustomKeyType;
		}
	}

	public string ModId { get; internal set; }

	public virtual IEnumerable<Type> ExtraSaveType => new Type[0];

	public virtual Type ModItemKeysType => null;

	public ModDefinition()
	{
	}

	public virtual IEnumerable<CustomGDE> SetLoadingTargets()
	{
		Assembly assembly = GetType().Assembly;
		Type[] types = assembly.GetTypes();
		foreach (Type type in types)
		{
			if (typeof(CustomGDE).IsAssignableFrom(type) && !type.IsAbstract)
			{
				yield return type.GetSingletonAs<CustomGDE>();
			}
		}
	}

	public virtual void OnModDefLoaded()
	{
	}

	public virtual void AfterModGDELoaded()
	{
	}

	public virtual List<object> BattleSystem_ModIReturn()
	{
		return new List<object>();
	}

	public virtual List<object> BattleSystem_ModIReturn(Type type)
	{
		return new List<object>();
	}

	public virtual List<object> BattleChar_ModIReturn(Type type, BattleChar battleChar)
	{
		return new List<object>();
	}

	public virtual void AfterCustomGDESetValue(CustomGDE customGDE)
	{
	}

	internal void LoadAll()
	{
		List<CustomGDE> list = SetLoadingTargets().ToList();
		foreach (CustomGDE item in list)
		{
			item.ReadJson();
		}
		foreach (CustomGDE item2 in list)
		{
			item2.SetAndLoad();
		}
		ApplyCustomGDEAttribute();
		OnModDefLoaded();
	}

	public virtual string ModKey<GDE>() where GDE : CustomGDE
	{
		return ModId + ":" + typeof(GDE).AssemblyQualifiedName;
	}

	internal string ModKey(Type type)
	{
		if (type.IsSubclassOf(typeof(CustomGDE)))
		{
			return typeof(ModDefinition).GetMethods().FirstOrDefault((MethodInfo method) => method.IsGenericMethod).MakeGenericMethod(type)
				.Invoke(this, null) as string;
		}
		throw new Exception("type is not CustomGDE");
	}

	internal void UnLoad()
	{
		foreach (CustomGDE item in SetLoadingTargets())
		{
			item.Destroy();
		}
		GetType().DestorySingleton();
	}

	public void ApplyCustomGDEAttribute()
	{
		Type type = ModItemKeysType ?? GetType().Assembly.GetType(ModId + ".ModItemKeys");
		List<ModGDEInfo.GDEChangeDelBase> gDEChangeDelBases = ModManager.getModInfo(ModId).gdeinfo.gDEChangeDelBases;
		MethodInfo[] methods = GetType().GetMethods();
		foreach (MethodInfo methodInfo in methods)
		{
			foreach (CustomGDEAttribute customGDEAttribute in methodInfo.GetCustomGDEAttributes())
			{
				gDEChangeDelBases.Add(new ModGDEInfo.GDEChangeDel_FromMethod
				{
					myKey = customGDEAttribute.TargetKey,
					myField = customGDEAttribute.TargetField,
					myMethod = methodInfo,
					ModItemKeysType = (customGDEAttribute.ModItemKeysType ?? type),
					modDefinition = this
				});
			}
		}
		PropertyInfo[] properties = GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			foreach (CustomGDEAttribute customGDEAttribute2 in propertyInfo.GetCustomGDEAttributes())
			{
				gDEChangeDelBases.Add(new ModGDEInfo.GDEChangeDel_FromProperty
				{
					myKey = customGDEAttribute2.TargetKey,
					myField = customGDEAttribute2.TargetField,
					myProperty = propertyInfo,
					ModItemKeysType = (customGDEAttribute2.ModItemKeysType ?? type),
					modDefinition = this
				});
			}
		}
		FieldInfo[] fields = GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			foreach (CustomGDEAttribute customGDEAttribute3 in fieldInfo.GetCustomGDEAttributes())
			{
				gDEChangeDelBases.Add(new ModGDEInfo.GDEChangeDel_FromField
				{
					myKey = customGDEAttribute3.TargetKey,
					myField = customGDEAttribute3.TargetField,
					myFieldInfo = fieldInfo,
					ModItemKeysType = (customGDEAttribute3.ModItemKeysType ?? type),
					modDefinition = this
				});
			}
		}
	}
}
