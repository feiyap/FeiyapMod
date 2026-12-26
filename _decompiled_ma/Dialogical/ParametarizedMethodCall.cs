using System.Text.RegularExpressions;
using UnityEngine;

namespace Dialogical;

public struct ParametarizedMethodCall
{
	public string methodName;

	public string[] parameters;

	public bool hasParameters;

	public bool hasSOParameterSet;

	public bool TryInitialize(string methodWithParam, bool hasSOParameterSet)
	{
		string[] array = Regex.Replace(methodWithParam.Trim(), "\\s+", " ").Split(' ');
		try
		{
			if (array.Length == 0)
			{
				CantParseMessage();
				return false;
			}
			if (array.Length == 1)
			{
				methodName = array[0];
				parameters = null;
				hasParameters = false;
				return true;
			}
			methodName = array[0];
			if (hasSOParameterSet)
			{
				CantParseMessage("Method has both string parameters and SO parameter set. Operation aborted.");
				return false;
			}
			parameters = new string[array.Length - 1];
			for (int i = 1; i < array.Length; i++)
			{
				parameters[i - 1] = array[i];
			}
			hasParameters = true;
			return true;
		}
		catch
		{
			CantParseMessage();
			return false;
		}
	}

	private void CantParseMessage(string message = "Non-parsable method call supplied.")
	{
		Debug.LogError(message);
		methodName = string.Empty;
		parameters = null;
		hasParameters = false;
	}
}
