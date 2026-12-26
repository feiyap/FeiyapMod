using UnityEngine;

public class SmoothMoveWorld : MonoBehaviour
{
	public Vector3 SavePos;

	public Quaternion SaveQuater;

	public Vector3 CV;

	public bool Enable;

	public float smoothtime = 0.05f;

	public bool AllowEnable;

	public float CamSmooth = 3f;

	public bool Cam;

	private RectTransform Rect;

	private void Awake()
	{
		SavePos = base.transform.position;
		if (GetComponent<RectTransform>() != null)
		{
			Rect = GetComponent<RectTransform>();
		}
	}

	private void FixedUpdate()
	{
		if (Enable || AllowEnable)
		{
			if (Rect != null)
			{
				Rect.anchoredPosition = Vector3.SmoothDamp(Rect.anchoredPosition, SavePos, ref CV, smoothtime);
				if ((int)base.transform.position.x == (int)SavePos.x && (int)base.transform.position.y == (int)SavePos.y)
				{
					Enable = false;
				}
			}
			else
			{
				base.transform.position = Vector3.SmoothDamp(base.transform.position, SavePos, ref CV, smoothtime);
				if ((int)base.transform.position.x == (int)SavePos.x && (int)base.transform.position.y == (int)SavePos.y && (int)base.transform.position.z == (int)SavePos.z)
				{
					Enable = false;
				}
			}
		}
		if (Cam)
		{
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, SaveQuater, CamSmooth * Time.deltaTime);
		}
	}

	public void Move(Vector3 Pos)
	{
		SavePos = Pos;
		Enable = true;
	}

	public void AlignMove()
	{
		SavePos = base.transform.GetComponent<RectTransform>().anchoredPosition;
		Enable = true;
	}

	public void Rotate(Quaternion Quater)
	{
		SaveQuater = Quater;
	}

	public void Stop()
	{
		Enable = false;
	}
}
