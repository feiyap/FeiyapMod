using UnityEngine;

public class Story_DarkNessMartrialScript : MonoBehaviour
{
	public Material MainM;

	public float Fade;

	private void Start()
	{
	}

	private void Update()
	{
		MainM.SetFloat("_DirectionalAlphaFadeFade", Fade);
	}
}
