using DG.Tweening;
using UnityEngine;

public class CardAniView : MonoBehaviour
{
	public Animator Ani;

	public float YRand;

	public AnimationCurve XCurve;

	public AnimationCurve YCurve;

	public void Update()
	{
	}

	public void Draw()
	{
		YRand = Random.Range(-3f, 3f);
		base.transform.localPosition = Vector3.zero;
		float endValue = 450f;
		float num = 48 * (BattleSystem.instance.ActWindow.Window.transform.childCount + 1);
		GetComponent<RectTransform>().DOAnchorPosX(endValue, 0.25f).SetEase(XCurve);
		GetComponent<RectTransform>().DOAnchorPosY(0f - num, 0.25f).SetEase(YCurve);
		Ani.Play("CardOut");
	}

	public void Input()
	{
		base.transform.localPosition = Vector3.zero;
		Ani.Play("CardIn");
	}

	public void SelfDestroy()
	{
		Object.Destroy(base.gameObject);
	}
}
