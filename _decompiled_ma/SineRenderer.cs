using System;
using UnityEngine;

public class SineRenderer : MonoBehaviour
{
	public LineRenderer MyLineRenderer;

	[Tooltip("점의 갯수")]
	public int points;

	[Tooltip("위아래 높이")]
	public float amplitude = 1f;

	[Tooltip("한 파장의 길이")]
	public float frequency = 1f;

	[Tooltip("시작점, 끝점")]
	public Vector2 xLimits = new Vector2(0f, 1f);

	[Tooltip("움직이는 속도")]
	public float movementSpeed = 1f;

	private void Start()
	{
		MyLineRenderer = GetComponent<LineRenderer>();
	}

	private void Draw()
	{
		float x = xLimits.x;
		float num = (float)Math.PI * 2f;
		float y = xLimits.y;
		MyLineRenderer.positionCount = points;
		for (int i = 0; i < points; i++)
		{
			float t = (float)i / (float)(points - 1);
			float num2 = Mathf.Lerp(x, y, t);
			float y2 = amplitude * Mathf.Sin(num * frequency * num2 + Time.timeSinceLevelLoad * movementSpeed);
			MyLineRenderer.SetPosition(i, new Vector3(num2, y2, 1f));
		}
	}

	private void Update()
	{
		Draw();
	}
}
