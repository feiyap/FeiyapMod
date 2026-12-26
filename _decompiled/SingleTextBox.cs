using UnityEngine;
using UnityEngine.UI;

public class SingleTextBox : MonoBehaviour
{
	private string TextString = "";

	private Text TextUI;

	private int TextNum;

	private bool Destroyflag;

	private void Start()
	{
		TextUI = base.transform.GetChild(0).GetComponent<Text>();
		TextString = TextUI.text;
		TextUI.text = "";
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
		if (TextUI.text != TextString)
		{
			if (Time.frameCount % 3 <= 0)
			{
				TextUI.text = TextUI.text.Insert(TextNum, TextString[TextNum].ToString());
				TextNum++;
			}
		}
		else if (!Destroyflag)
		{
			Object.Destroy(base.gameObject, 3f);
			Destroyflag = true;
		}
	}

	public void Init(Vector2 Pos, string TalkText)
	{
		TextString = TalkText;
		base.transform.localPosition = Pos;
	}

	public void Init(Transform Pos, string TalkText)
	{
		TextString = TalkText;
		base.transform.position = Pos.position;
	}
}
