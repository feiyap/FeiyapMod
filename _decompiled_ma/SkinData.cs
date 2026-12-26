using System;

[Serializable]
public struct SkinData(string _charKey, string _skinKey)
{
	public string charKey = _charKey;

	public string skinKey = _skinKey;
}
