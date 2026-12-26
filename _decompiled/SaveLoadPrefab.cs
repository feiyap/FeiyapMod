using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveLoadPrefab : MonoBehaviour
{
	public Image MainImage;

	public TextMeshProUGUI NumText;

	public TextMeshProUGUI LoopText;

	public TextMeshProUGUI DateText;

	public TextMeshProUGUI CraditText;

	public GameObject On;

	public GameObject Off;

	public int Index;

	public string FileName;

	public SaveLoadUI Main;

	public void OnPointerClick()
	{
		Main.Click(this);
	}

	public void OnPointerEnter()
	{
		Main.Over(this);
	}

	public void OnPointerExit()
	{
		Main.Exit(this);
	}
}
