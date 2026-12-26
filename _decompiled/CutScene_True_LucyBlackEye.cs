using UnityEngine;

public class CutScene_True_LucyBlackEye : MonoBehaviour
{
	public Material MainM;

	public float Fade;

	private void Start()
	{
	}

	private void Update()
	{
		MainM.SetFloat("_SourceAlphaDissolveFade", Fade);
	}
}
