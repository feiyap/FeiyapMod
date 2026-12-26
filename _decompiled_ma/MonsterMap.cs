using UnityEngine;

public class MonsterMap : MonoBehaviour
{
	public EnemyShader _Shader;

	public GameObject Shadow;

	public SpriteRenderer MainSprite;

	public SpriteRenderer ShadowSprite;

	public SpriteRenderer CopySprite;

	public SpriteRenderer MotionSprite;

	public GameObject SelectOutlineObj;

	public GameObject CastingOutlineObj;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void FlashOn()
	{
		_Shader.FlashOn();
	}

	public void FlashOff()
	{
		_Shader.FlashOff();
	}
}
