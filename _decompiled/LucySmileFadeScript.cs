using UnityEngine;

public class LucySmileFadeScript : MonoBehaviour
{
	public float Fade;

	public Material MyMat;

	private void Update()
	{
		MyMat.SetFloat("_SourceAlphaDissolveFade", Fade);
	}
}
