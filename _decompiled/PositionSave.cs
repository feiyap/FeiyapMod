using UnityEngine;

public class PositionSave : MonoBehaviour
{
	public Vector3 Pos;

	public Vector3 Scale;

	public string ParentName;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Save()
	{
		Pos = GetComponent<RectTransform>().localPosition;
		Scale = GetComponent<RectTransform>().localScale;
		ParentName = base.transform.parent.name;
	}

	public GameObject SetPerent()
	{
		if (GameObject.Find(ParentName) != null)
		{
			base.transform.SetParent(GameObject.Find(ParentName).transform);
		}
		else
		{
			base.transform.SetParent(GameObject.FindWithTag("MainUICanvas").transform);
		}
		return Set();
	}

	public GameObject Set()
	{
		base.transform.localPosition = Pos;
		base.transform.localScale = Scale;
		return base.gameObject;
	}
}
