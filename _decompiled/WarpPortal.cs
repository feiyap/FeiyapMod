using UnityEngine;

public class WarpPortal : MonoBehaviour
{
	public Sprite Open;

	public SpriteRenderer Mainimage;

	public DLight Light;

	private void Start()
	{
	}

	private void Update()
	{
		if (StageSystem.instance != null)
		{
			_ = StageSystem.instance.Map;
		}
	}
}
