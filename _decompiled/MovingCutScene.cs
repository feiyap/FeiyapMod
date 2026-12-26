using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class MovingCutScene : MonoBehaviour
{
	private Animator MainAni;

	private CanvasGroup MainGruop;

	private int NowNum;

	private float Alpha;

	public bool Debug;

	private void Start()
	{
		MainGruop = base.gameObject.AddComponent<CanvasGroup>();
		MainAni = GetComponent<Animator>();
		MainGruop.interactable = false;
		MainGruop.blocksRaycasts = false;
		MainGruop.alpha = 0f;
		if (Alpha != 1f)
		{
			Alpha = 0f;
		}
	}

	private void Update()
	{
		MainGruop.alpha = Alpha;
	}

	public void StartCut(float Time)
	{
		DOTween.To(() => Alpha, delegate(float x)
		{
			Alpha = x;
		}, 1f, Time);
	}

	public void Next()
	{
		NowNum++;
		MainAni.SetInteger("New Int", NowNum);
	}

	public IEnumerator EndIenum(float Time, bool BlackOut)
	{
		if (BlackOut)
		{
			GameObject obj = Object.Instantiate(UIManager.inst.BlackOut, base.transform);
			obj.transform.SetAsLastSibling();
			obj.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
			obj.GetComponent<Image>().DOFade(1f, Time);
		}
		else
		{
			DOTween.To(() => Alpha, delegate(float x)
			{
				Alpha = x;
			}, 0f, Time);
		}
		yield return new WaitForSecondsRealtime(Time);
		Object.Destroy(base.gameObject);
	}
}
