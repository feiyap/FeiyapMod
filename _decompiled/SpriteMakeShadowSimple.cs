using UnityEngine;

public class SpriteMakeShadowSimple : MonoBehaviour
{
	private ShadowToShader childshadow;

	public SpriteRenderer mainsp;

	private void Start()
	{
		mainsp = GetComponent<SpriteRenderer>();
		if (base.transform.parent.GetComponent<SpriteMakeShadowSimple>() == null)
		{
			GameObject gameObject = Object.Instantiate(base.gameObject, base.transform, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.layer = 16;
			childshadow = gameObject.AddComponent<ShadowToShader>();
		}
	}

	public void Update()
	{
		if (mainsp != null && childshadow != null && childshadow.mainsp != null)
		{
			childshadow.mainsp.color = mainsp.color;
		}
	}
}
