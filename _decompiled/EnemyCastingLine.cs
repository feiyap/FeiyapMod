using UnityEngine;

public class EnemyCastingLine : MonoBehaviour
{
	public LineRenderer line;

	public Vector3 StartPos;

	public Vector3 EndPos;

	public Vector3 Offset;

	public Transform TargetTr;

	private void Draw()
	{
		if (TargetTr != null)
		{
			StartPos = base.transform.position;
			EndPos = Camera.main.ScreenToWorldPoint(TargetTr.transform.position) + Offset;
		}
		line.SetPosition(0, StartPos);
		line.SetPosition(1, EndPos);
	}

	private void Update()
	{
		Draw();
	}
}
