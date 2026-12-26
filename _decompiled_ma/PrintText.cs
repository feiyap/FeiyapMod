using TMPro;
using UnityEngine;

public class PrintText : MonoBehaviour
{
	public string TextString = "";

	public TextMeshProUGUI TextUI;

	private int TextNum;

	public bool OutEnd;

	public bool init;

	private void Start()
	{
		TextUI = GetComponent<TextMeshProUGUI>();
		TextUI.text = "";
	}

	private void Update()
	{
		if (TextUI.text != TextString)
		{
			if (Time.frameCount % 4 >= 1)
			{
				TextUI.text = TextUI.text.Insert(TextNum, TextString[TextNum].ToString());
				TextNum++;
			}
		}
		else
		{
			OutEnd = true;
		}
	}

	public void TextInput(string inText)
	{
		TextString = inText;
		TextNum = 0;
		OutEnd = false;
		init = true;
	}
}
