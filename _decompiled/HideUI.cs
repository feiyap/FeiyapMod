using UnityEngine;

public class HideUI : MonoBehaviour
{
	public bool FieldAlignAlly;

	private bool fieldalign;

	private void Start()
	{
		if (FieldAlignAlly)
		{
			if (FieldSystem.instance.FieldAllyAlign.activeInHierarchy)
			{
				fieldalign = true;
			}
			else
			{
				fieldalign = false;
			}
			FieldSystem.instance.FieldAllyAlign.SetActive(value: false);
		}
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
		if (fieldalign)
		{
			FieldSystem.instance.FieldAllyAlign.SetActive(value: true);
		}
	}
}
