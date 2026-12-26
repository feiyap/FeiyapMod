using UnityEngine;

public class FakeCradit_Alpha : MonoBehaviour
{
	public Material MainM;

	public float Fade;

	private void Start()
	{
	}

	private void Update()
	{
		MainM.SetFloat("_DirectionalGlowFadeFade", Fade);
	}
}
