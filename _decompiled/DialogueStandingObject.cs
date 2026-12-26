using UnityEngine;

public class DialogueStandingObject : MonoBehaviour
{
	public Animator MainAni;

	public SpriteRenderer Standing1;

	public SpriteRenderer Standing1Back;

	public SpriteRenderer Standing2;

	public SpriteRenderer Standing2Back;

	public SpriteRenderer StandingEffect;

	public Transform CamPos;

	public Shake shake;

	public StandingInfo CharStandingInfo;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Init(Sprite DefultSprite)
	{
		Standing1.sprite = DefultSprite;
		Standing1Back.sprite = DefultSprite;
		Standing2Back.sprite = null;
		Standing2.sprite = null;
		CamPos.localPosition = new Vector3(0f, 0f, -8f);
	}

	public void ChangeSprite(Sprite ChangeSprite)
	{
		CharStandingInfo = null;
		MainAni.Play("StandingSprite");
		Standing2.sprite = ChangeSprite;
		Standing2Back.sprite = ChangeSprite;
		StandingEffect.sprite = ChangeSprite;
		foreach (StandingInfo info in UIManager.St_Infos.Infos)
		{
			if (info.SpriteNameList.Find((string a) => a == ChangeSprite.name) != null)
			{
				CharStandingInfo = info;
				CamPos.localPosition = new Vector3(0f, 0.6f + info.Height, -8f);
				break;
			}
		}
	}

	public void SpriteChangeAniEnd()
	{
		Standing1.sprite = Standing2.sprite;
		Standing1Back.sprite = Standing2.sprite;
		Standing2.sprite = null;
		Standing2Back.sprite = null;
	}
}
