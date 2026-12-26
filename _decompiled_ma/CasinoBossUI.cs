using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CasinoBossUI : MonoBehaviour
{
	public CanvasGroup Alpha;

	public Animator MyAni;

	public GameObject LucyLightObj;

	public GameObject BossLightObj;

	public Text Txt_lucyNum;

	public Text Txt_bossNum;

	public Text Txt_goldNum;

	public GameObject _lucyFadeObj;

	public GameObject _bossFadeObj;

	public GameObject _goldFadeObj;

	public int JACK;

	public void Init()
	{
		LucyLightObj.SetActive(value: true);
		BossLightObj.SetActive(value: true);
	}

	public void SetNum(string type, string num)
	{
		if (!(Txt_lucyNum == null) && !(Txt_bossNum == null) && !(Txt_goldNum == null))
		{
			switch (type)
			{
			case "Lucy":
				Txt_lucyNum.text = num + "/ " + JACK;
				break;
			case "Boss":
				Txt_bossNum.text = num + "/ " + JACK;
				break;
			case "Gold":
				Txt_goldNum.text = num;
				break;
			}
		}
	}

	public IEnumerator Co_SetActive(bool b)
	{
		bool flag = false;
		if (b)
		{
			Alpha.DOFade(1f, 1f).OnComplete(delegate
			{
				flag = true;
			});
		}
		else
		{
			Alpha.DOFade(0f, 1f).OnComplete(delegate
			{
				flag = true;
			});
		}
		yield return new WaitUntil(() => flag);
		if (!b)
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void OnEnable()
	{
		Alpha.alpha = 0f;
	}
}
