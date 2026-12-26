using DG.Tweening;
using UnityEngine;

public class EnemyCastingLineV2 : MonoBehaviour
{
	public enum EPos
	{
		WORLDTOSCREEN,
		SCREENTOWORLD,
		WORLDPOS,
		LOCALPOS,
		ANCHORPOS,
		WORLDTOSCREENVECTOR,
		SCREENTOWORLDVECTOR,
		WORLDTOSCREENVECTOR1,
		SCREENTOWORLDVECTOR1
	}

	public Transform OriginTr;

	public Vector3 OriginPos;

	public Transform TargetTr;

	public Vector3 TargetPos;

	public EPos epos;

	private void Draw()
	{
		base.transform.DOLocalMoveX(TargetPos.x, 0.2f).SetEase(Ease.InQuad).From();
		base.transform.DOLocalMoveY(TargetPos.y, 0.2f).SetEase(Ease.OutQuad).From();
	}

	public void Init()
	{
		base.transform.SetParent(BattleSystem.instance.ActWindow.transform);
		OriginPos = OriginTr.position;
		base.transform.position = OriginPos;
		Vector3 targetPos = Camera.main.WorldToScreenPoint(TargetTr.position) - new Vector3(Screen.width / 2, Screen.height / 2, 0f);
		TargetPos = targetPos;
		Draw();
	}
}
