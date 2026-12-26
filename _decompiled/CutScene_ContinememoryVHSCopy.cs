using UnityEngine;

public class CutScene_ContinememoryVHSCopy : MonoBehaviour
{
	public postVHSPro MainVHSEffect;

	public postVHSPro uivhs;

	private void Start()
	{
		uivhs = UIManager.inst.UIcamera.GetComponent<postVHSPro>();
		uivhs.GetComponent<Animator>().enabled = false;
		uivhs.enabled = true;
		uivhs.fisheyeOn = true;
		uivhs.vignetteOn = true;
	}

	private void Update()
	{
		uivhs.bleedAmount = MainVHSEffect.bleedAmount;
		uivhs.cutoffFadeX = MainVHSEffect.cutoffFadeX;
		uivhs.cutoffFadeY = MainVHSEffect.cutoffFadeY;
		uivhs.fisheyeBend = MainVHSEffect.fisheyeBend;
		uivhs.tapeNoiseOn = MainVHSEffect.tapeNoiseOn;
		uivhs.tapeNoiseTH = MainVHSEffect.tapeNoiseTH;
		uivhs.vignetteAmount = MainVHSEffect.vignetteAmount;
	}

	public void OnDisable()
	{
		uivhs.fisheyeOn = false;
		uivhs.vignetteOn = false;
		uivhs.enabled = false;
		uivhs.GetComponent<Animator>().enabled = true;
	}

	public void OnDestroy()
	{
		uivhs.fisheyeOn = false;
		uivhs.vignetteOn = false;
		uivhs.enabled = false;
		uivhs.GetComponent<Animator>().enabled = true;
	}
}
