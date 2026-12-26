using System.Collections.Generic;
using System.Linq;
using I2.Loc;
using TMPro;
using UnityEngine;

public class LocalizeTextList : MonoBehaviour
{
	public List<LocalizedString> _localizedStringList;

	private TextMeshProUGUI _myText;

	private void Start()
	{
		if (GetComponent<TextMeshProUGUI>() != null)
		{
			_myText = GetComponent<TextMeshProUGUI>();
		}
		if (_myText == null)
		{
			_myText = base.gameObject.AddComponent<TextMeshProUGUI>();
		}
		string text = "";
		foreach (LocalizedString item in _localizedStringList.Where((LocalizedString a) => !string.IsNullOrEmpty(a)))
		{
			text += item;
			if ((string)item == (string)_localizedStringList[_localizedStringList.Count - 1])
			{
				break;
			}
			text += " / ";
		}
		_myText.text = text;
	}
}
