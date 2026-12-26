using DG.Tweening;
using UnityEngine;

public class SkillButton_CastingArrow : MonoBehaviour
{
	private void OnEnable()
	{
		base.transform.DORewind();
		base.transform.DOLocalMoveX(-315f, 1f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.OutQuad);
	}

	private void OnDisable()
	{
		base.transform.DOKill();
		base.transform.localPosition = new Vector3(-285f, base.transform.localPosition.y, base.transform.localPosition.z);
	}
}
