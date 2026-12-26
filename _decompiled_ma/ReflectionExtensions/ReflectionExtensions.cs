using System;
using System.Linq;
using System.Reflection;

namespace ReflectionExtensions;

public static class ReflectionExtensions
{
	private const BindingFlags DefaultBindingFlags = (BindingFlags)(-1);

	public static void ModifyField<TObject>(this TObject obj, string fieldName, object value)
	{
		FieldInfo field = obj.GetType().GetField(fieldName, (BindingFlags)(-1));
		if (field != null)
		{
			field.SetValue(obj, value);
		}
	}

	public static void ModifyField<TObject>(this TObject obj, string fieldName, object value, BindingFlags flags)
	{
		FieldInfo field = obj.GetType().GetField(fieldName, flags);
		if (field != null)
		{
			field.SetValue(obj, value);
		}
	}

	public static void ModifyFieldWithTypeConvert<TObject>(this TObject obj, string fieldName, object value, BindingFlags flags = (BindingFlags)(-1))
	{
		FieldInfo field = obj.GetType().GetField(fieldName, flags);
		if (!(field == null))
		{
			object value2 = Convert.ChangeType(value, field.FieldType);
			field.SetValue(obj, value2);
		}
	}

	public static object GetFieldValue<TObject>(this TObject obj, string fieldName)
	{
		FieldInfo field = obj.GetType().GetField(fieldName, (BindingFlags)(-1));
		if (!(field != null))
		{
			return null;
		}
		return field.GetValue(obj);
	}

	public static object GetFieldValue<TObject>(this TObject obj, string fieldName, BindingFlags flags)
	{
		FieldInfo field = obj.GetType().GetField(fieldName, flags);
		if (!(field != null))
		{
			return null;
		}
		return field.GetValue(obj);
	}

	public static object CallMethod(this object obj, string methodName, params object[] args)
	{
		Type type = obj.GetType();
		MethodInfo methodInfo = ((args.Length != 0) ? type.GetMethod(methodName, (BindingFlags)(-1), null, CallingConventions.Any, args.Select((object arg) => arg.GetType()).ToArray(), null) : type.GetMethod(methodName, (BindingFlags)(-1)));
		if (methodInfo == null)
		{
			throw new ArgumentException("Unable to find method " + methodName + " with given parameters.");
		}
		return methodInfo.Invoke(obj, (args.Length == 0) ? null : args);
	}

	public static object CallMethod(this object obj, string methodName, BindingFlags bindingAttr, params object[] args)
	{
		Type type = obj.GetType();
		MethodInfo methodInfo = ((args.Length != 0) ? type.GetMethod(methodName, bindingAttr, null, CallingConventions.Any, args.Select((object arg) => arg.GetType()).ToArray(), null) : type.GetMethod(methodName, bindingAttr));
		if (methodInfo == null)
		{
			throw new ArgumentException("Unable to find method " + methodName + " with given parameters.");
		}
		return methodInfo.Invoke(obj, (args.Length == 0) ? null : args);
	}
}
