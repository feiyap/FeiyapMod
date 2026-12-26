using System.Collections;
using TMPro;
using UnityEngine;

public class TMP_Count : MonoBehaviour
{
	public TextMeshProUGUI TMP_MyText;

	private const string ORIGIN_STR = "({0}/{1})";

	public int _maxNum = 100;

	public int _nowNum;

	public float _delay = 0.16f;

	private void Start()
	{
		if (TMP_MyText == null)
		{
			TMP_MyText = GetComponent<TextMeshProUGUI>();
		}
	}

	public IEnumerator Co_CountUp()
	{
		while (_nowNum < _maxNum)
		{
			yield return new WaitForSeconds(_delay);
			_nowNum++;
			TMP_MyText.text = $"({_nowNum}/{_maxNum})";
		}
		yield return new WaitForSeconds(1.8f);
		TMP_MyText.text = "COMPLETE!";
		yield return new WaitForSeconds(1.4f);
	}

	public void CountUp()
	{
		UIManager.inst.StartCoroutine(Co_CountUp());
	}
}
