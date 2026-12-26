using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectDataPrefab : MonoBehaviour
{
	public Image MainImage;

	public SaveLoadUI Main;

	public TextMeshProUGUI NumText;

	public TextMeshProUGUI LoopText;

	public TextMeshProUGUI DateText;

	public TextMeshProUGUI CraditText;

	public void Init(SaveLoadPrefab s)
	{
		NumText.text = s.NumText.text;
		LoopText.text = s.LoopText.text;
		DateText.text = s.DateText.text;
		CraditText.text = s.CraditText.text;
	}
}
