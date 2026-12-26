using UnityEngine;

public class SpriteShadow : MonoBehaviour
{
	public GameObject Shadow;

	public bool IsStatic;

	private SpriteRenderer Thisr;

	private SpriteRenderer Shadowr;

	private void Start()
	{
		Shadow = (GameObject)Object.Instantiate(Resources.Load("Prefebs/Shadow"));
		Thisr = GetComponent<SpriteRenderer>();
		Shadowr = Shadow.GetComponent<SpriteRenderer>();
		Shadowr.sprite = Thisr.sprite;
		Shadow.transform.SetParent(base.transform);
		Shadow.transform.localPosition = new Vector3(0f, 0f);
		Shadow.transform.localScale = new Vector3(1f, 0.37f, 1f);
		Shadow.GetComponent<SkewController>().OneUpdate();
	}

	private void Update()
	{
		if (!IsStatic)
		{
			Shadowr.sprite = Thisr.sprite;
		}
		Shadow.GetComponent<SkewController>().SetHorizontalSkew();
		if (IsStatic)
		{
			base.enabled = false;
		}
	}
}
