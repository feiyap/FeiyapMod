using UnityEngine;
using UnityEngine.UI;

public class BlurBackground : MonoBehaviour
{
	public static BlurBackground Back;

	public Image MyImage;

	private void Start()
	{
		Back = this;
	}

	private void Update()
	{
		MyImage.enabled = false;
	}
}
