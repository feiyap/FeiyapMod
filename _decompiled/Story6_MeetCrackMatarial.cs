using UnityEngine;
using UnityEngine.UI;

public class Story6_MeetCrackMatarial : MonoBehaviour
{
	public float Fade;

	public float NoiseFactor;

	public float Width;

	public float Invert;

	public Image MainMaterial;

	private void Start()
	{
	}

	private void Update()
	{
		MainMaterial.material.SetFloat("_SourceAlphaDissolveInvert", Invert);
		MainMaterial.material.SetFloat("_SourceAlphaDissolveNoiseFactor", NoiseFactor);
		MainMaterial.material.SetFloat("_SourceAlphaDissolveFade", Fade);
		MainMaterial.material.SetFloat("_SourceAlphaDissolveWidth", Width);
	}
}
