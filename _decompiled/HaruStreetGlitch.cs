using System.Collections;
using Spine.Unity;
using UnityEngine;

public class HaruStreetGlitch : MonoBehaviour
{
	public SkeletonRenderer Haru;

	public Material HaruSwitchMaterial;

	public Material HaruNomalMaterial;

	public Animator StreetFloor;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Glitch1()
	{
		GlitchFx component = UIManager.inst.UIcamera.GetComponent<GlitchFx>();
		component.enabled = true;
		component.intensity = 0.1f;
	}

	public void Glitch2()
	{
		StartCoroutine(_Glitch2());
	}

	public void GlitchEnd()
	{
		GlitchFx component = UIManager.inst.UIcamera.GetComponent<GlitchFx>();
		component.enabled = false;
		component.intensity = 0f;
		UIManager.inst.UIcameraAni.Play("UIDefult");
	}

	public IEnumerator _Glitch2()
	{
		UIManager.inst.UIcameraAni.Play("UI_VoiceRecordGlitch");
		StreetFloor.Play("StreetFloorAnim");
		Haru.CustomMaterialOverride.Add(HaruNomalMaterial, HaruSwitchMaterial);
		yield return new WaitForSecondsRealtime(2f);
		UIManager.inst.UIcameraAni.Play("UI_TextGlitch");
	}
}
