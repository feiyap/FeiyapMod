using UnityEngine;

public class MonsterCapture : MonoBehaviour
{
	public SpriteRenderer sprite;

	public Camera CaptureCam;

	private void Start()
	{
		int num = 1080;
		int num2 = 486;
		int num3 = (int)((float)num * 0.75f);
		RenderTexture renderTexture = new RenderTexture(1920, num, 24);
		CaptureCam.targetTexture = renderTexture;
		Texture2D texture2D = new Texture2D(num2, num3, TextureFormat.ARGB32, mipChain: false);
		new Rect(0f, 0f, texture2D.width, texture2D.height);
		CaptureCam.Render();
		RenderTexture.active = renderTexture;
		texture2D.ReadPixels(new Rect(0f, 0f, num2, num3), 0, 0);
		texture2D.Apply();
		Rect rect = new Rect(0f, 0f, num2, num3);
		sprite.sprite = Sprite.Create(texture2D, rect, new Vector2(0.5f, 0.5f));
	}
}
