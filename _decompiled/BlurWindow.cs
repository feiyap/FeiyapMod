using UnityEngine;

public class BlurWindow : MonoBehaviour
{
	private GameObject MyCanvas;

	private void Start()
	{
		FindCanvas();
	}

	private void Update()
	{
		base.transform.Find("BlurImage").transform.position = MyCanvas.transform.position;
	}

	public void EditorUpdate()
	{
		FindCanvas();
		if (MyCanvas != null)
		{
			base.transform.Find("BlurImage").transform.position = MyCanvas.transform.position;
		}
	}

	public void FindCanvas()
	{
		Transform parent = base.transform;
		while (true)
		{
			if (parent.GetComponent<Canvas>() != null)
			{
				MyCanvas = parent.gameObject;
				break;
			}
			if (!(base.transform.parent == null))
			{
				parent = parent.parent;
				continue;
			}
			break;
		}
	}
}
