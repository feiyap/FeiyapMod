using UnityEngine;
using UnityEngine.Rendering;

public class ShadowToShader : MonoBehaviour
{
	public Material MyMater;

	public SpriteRenderer mainsp;

	private void Start()
	{
		mainsp = GetComponent<SpriteRenderer>();
		MyMater = new Material(mainsp.material.shader);
		MyMater.CopyPropertiesFromMaterial(mainsp.material);
		mainsp.material = MyMater;
		mainsp.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
	}

	private void Update()
	{
		MyMater.color = mainsp.color;
	}
}
