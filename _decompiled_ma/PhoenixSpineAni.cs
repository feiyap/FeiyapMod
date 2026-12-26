using System.Collections;
using DG.Tweening;
using DarkTonic.MasterAudio;
using Spine.Unity;
using UnityEngine;

public class PhoenixSpineAni : MonoBehaviour
{
	[Header("함수 이름 <ImPhoenix> 대기 ~초")]
	public SkeletonAnimation Phoenix;

	public Transform CamPos;

	public GameObject PhoenixParticle;

	public GameObject MainParticle;

	private void Start()
	{
		MainParticle = Object.Instantiate(PhoenixParticle, Phoenix.transform);
		MainParticle.SetActive(value: false);
		MainParticle.transform.localPosition = Vector3.zero;
	}

	private void Update()
	{
	}

	public void ImPhoenix()
	{
		StartCoroutine(_ImPhoenix());
	}

	public IEnumerator _ImPhoenix()
	{
		yield return new WaitForSecondsRealtime(0.1f);
		FieldSystem.instance.MainCamera.GetComponent<SmoothMove>().enabled = false;
		FieldSystem.instance.MainCamera.transform.DOMove(Vector3.Lerp(CamPos.position - FieldSystem.instance.CameraPos, CamPos.position, 0.5f), 0.5f).SetEase(Ease.InOutSine);
		FieldSystem.instance.MainCamera.transform.DORotate(FieldSystem.instance.CameraAngle, 0.5f);
		yield return new WaitForSecondsRealtime(0.3f);
		Phoenix.loop = false;
		Phoenix.AnimationName = "ImPhoenix";
		Camera.main.GetComponent<Shake>().ShakeEndbled(10f, 10f, 40);
		yield return new WaitForSecondsRealtime(1f);
		Camera.main.GetComponent<Shake>().ShakeEndbled(25f, 25f, 17);
		FieldSystem.instance.MainCamera.transform.DOMove(Vector3.Lerp(CamPos.position - FieldSystem.instance.CameraPos, CamPos.position, 0.3f), 0.1f).SetEase(Ease.InOutSine);
		FieldSystem.instance.MainCamera.transform.DORotate(FieldSystem.instance.CameraAngle, 0.2f);
		MainParticle.SetActive(value: true);
		MasterAudio.PlaySound("PhoenixWingFire");
		MasterAudio.PlaySound("PhoenixWing");
	}

	public void PhoenixEnd()
	{
		Phoenix.loop = true;
		Phoenix.AnimationName = "standing2";
	}
}
