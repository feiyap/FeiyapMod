using TMPro;
using UnityEngine;

public class ButtonBold : MonoBehaviour
{
	public TextMeshProUGUI mytext;

	public string Maintext;

	public void PEnter()
	{
		mytext.fontStyle = FontStyles.Bold;
	}

	public void PExit()
	{
		mytext.fontStyle = FontStyles.Normal;
	}

	private void Start()
	{
		Maintext = mytext.text;
	}

	private void Update()
	{
	}
}
