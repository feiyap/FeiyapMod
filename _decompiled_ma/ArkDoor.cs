using UnityEngine;

public class ArkDoor : MonoBehaviour
{
	public Sprite Close;

	public Sprite Open;

	public SpriteRenderer MainImage;

	public DLight Light;

	private void Start()
	{
		Light.LightOn = true;
	}

	private void Update()
	{
	}
}
